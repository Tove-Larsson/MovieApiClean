# MovieApi

ASP.NET Core Web API (.NET 10) with Entity Framework Core and SQL Server. It started as Övning 3 (a single-project API) and was refactored into a layered architecture in Övning 5. The API manages movies, their details, genres, reviews and actors.

## Tech stack
- ASP.NET Core Web API (controllers, OpenAPI)
- Entity Framework Core (code first, migrations) and SQL Server
- JSON Patch (`Microsoft.AspNetCore.JsonPatch.SystemTextJson`)
- xUnit and Moq for unit tests

## Solution structure
```text
MovieApi.slnx
├── MovieApi                  Startup: DI registration, exception handler, request pipeline
├── Movie.Presentation        Controllers (HTTP requests and responses)
├── Movie.Service.Contracts   Service interfaces (IServiceManager, IMovieService, IActorService, IReviewService)
├── Movie.Services            Service implementations, business rules, ServiceManager
├── Movie.Core                Entities, DTOs, repository and unit of work interfaces, paging, exceptions
├── Movie.Data                MovieApiContext, repositories, UnitOfWork, migrations, seed data
└── Movie.Services.Tests      Unit tests for the service layer
```

A request flows like this:
`Controller -> IServiceManager -> service -> IUnitOfWork -> repository -> DbContext`

- Controllers only talk to `IServiceManager`. They have no reference to the `DbContext` or the unit of work, and `Movie.Presentation` does not reference `Movie.Data`.
- The controllers live in `Movie.Presentation` and are registered in `MovieApi` with `AddApplicationPart`.
- Services contain the business rules and map entities to DTOs manually (no AutoMapper).
- `Movie.Core` does not reference any other project.
- `MovieApi` is the composition root: it is the only project that registers the `DbContext` and `UnitOfWork`.
- `UnitOfWork` and `ServiceManager` are registered as scoped (one instance per request). They create repositories and services with `new` each time a property is read. This is cheap because they have no state of their own and all share the same `DbContext`.
- The movie entity is called `VideoMovie` to avoid a name clash with the `Movie.*` namespaces.

## Getting started
1. Clone the repository.
2. Check the connection string `MovieApiConnection` in `MovieApi/appsettings.json` and change it to match your SQL Server instance (database name: `MovieDb`).
3. Apply the migrations. They live in `Movie.Data`, so both projects must be given:
   - Package Manager Console: Default project = `Movie.Data`, Startup project = `MovieApi`, then `Update-Database`
   - or `dotnet ef database update --project Movie.Data --startup-project MovieApi`
4. Run the `MovieApi` project and open the OpenAPI page, or test with Postman. Local URL: `https://localhost:7041`

The database is seeded with `HasData` in `MovieApiContext`:
- Four genres: Sci-Fi (1), Fantasy (2), Drama (3) and Documentary (4)
- Three movies (The Lord of the Rings trilogy, all Fantasy) with details, reviews, actors and actor roles

## Data model
- **VideoMovie:** `Id`, `Title`, `Year`, `GenreId`, `Duration`. Has one optional `MovieDetails`, many `Reviews` and many `Actors` through `MovieActor`.
- **Genre:** `Id`, `Name`. One genre can have many movies, and every movie has exactly one genre.
- **MovieDetails:** `Id`, `Synopsis`, `Language`, `Budget` (1:1 with `VideoMovie`).
- **Review:** `Id`, `ReviewerName`, `Comment`, `Rating` (1:M with `VideoMovie`).
- **Actor:** `Id`, `Name`, `BirthYear`.
- **MovieActor:** `MovieId`, `ActorId`, `Role` (join entity for the N:M relation, composite key configured with Fluent API).

## Endpoints

### Movies
| Method | Route | Description |
| :--- | :--- | :--- |
| `GET` | `/api/movies` | Paged list. Optional filters: `?genre=Fantasy&year=2001` (the genre filter matches the genre name) |
| `GET` | `/api/movies/{id}` | Get one movie |
| `GET` | `/api/movies/{id}/details` | Movie with details, actors and reviews |
| `POST` | `/api/movies` | Create a movie (needs the id of an existing genre) |
| `PUT` | `/api/movies/{id}` | Update a movie |
| `PATCH` | `/api/movies/{id}` | Partially update a movie and its details (JSON Patch) |
| `DELETE` | `/api/movies/{id}` | Delete a movie |

Example body for `POST /api/movies` and `PUT /api/movies/{id}`:
```json
{
  "title": "The Matrix",
  "year": 1999,
  "genreId": 1,
  "duration": 136
}
```
Movies are returned with the genre name, for example `"genre": "Sci-Fi"`.

### Actors
| Method | Route | Description |
| :--- | :--- | :--- |
| `GET` | `/api/actors` | Paged list |
| `GET` | `/api/actors/{id}` | Get one actor |
| `POST` | `/api/actors` | Create an actor |
| `PUT` | `/api/actors/{id}` | Update an actor |
| `DELETE` | `/api/actors/{id}` | Delete an actor |
| `POST` | `/api/movies/{movieId}/actors/{actorId}` | Link an existing actor to a movie (no role) |
| `POST` | `/api/movies/{movieId}/actors` | Link an existing actor to a movie with a role (body below) |

Example body for `POST /api/movies/{movieId}/actors`:
```json
{
  "actorId": 4,
  "role": "Main antagonist"
}
```

### Reviews
| Method | Route | Description |
| :--- | :--- | :--- |
| `GET` | `/api/movies/{movieId}/reviews` | Paged list of reviews for a movie |
| `POST` | `/api/movies/{movieId}/reviews` | Add a review to a movie |
| `GET` | `/api/reviews` | Paged list of all reviews (extra) |
| `GET` | `/api/reviews/{id}` | Get one review (extra) |
| `PUT` | `/api/reviews/{id}` | Update a review (extra) |
| `DELETE` | `/api/reviews/{id}` | Delete a review |

## Paging
Every list endpoint accepts `page` (default 1) and `pageSize` (default 10, max 100). A `pageSize` above 100 is reduced to 100, and values below 1 are raised to 1.

`GET /api/movies?page=2&pageSize=2`

The response contains the items and the paging metadata in the body:
```json
{
  "data": [
    { "id": 3, "title": "The return of the king", "year": 2003, "genre": "Fantasy", "duration": 201 }
  ],
  "meta": {
    "totalItems": 5,
    "currentPage": 2,
    "pageSize": 2,
    "totalPages": 3
  }
}
```
`totalItems` is counted after the filters have been applied, so `?genre=Fantasy` only counts the Fantasy movies.

## Partial update with JSON Patch
`PATCH /api/movies/{id}` updates a movie and its details in the same request. Send the header `Content-Type: application/json-patch+json` and a list of operations:
```json
[
  { "op": "replace", "path": "/title", "value": "New title" },
  { "op": "replace", "path": "/budget", "value": 5000 }
]
```
- Patchable paths: `/title`, `/year`, `/duration`, `/synopsis`, `/language` and `/budget`. The genre is changed with `PUT`.
- The patch is applied to a copy of the movie first. Field validation and business rules are checked on the result, and nothing is saved if a rule is broken.
- If the movie has no details yet, they are created when any of the details fields is patched. A missing synopsis or language becomes an empty string.
- An invalid patch document (for example an unknown path) results in `400`.

## DTOs and validation
The API uses DTOs instead of exposing the entities: `MovieDto`, `MovieDetailDto`, `MovieCreateDto`, `MovieUpdateDto`, `MoviePatchDto`, `ActorDto`, `ActorCreateDto`, `ActorUpdateDto`, `ReviewDto`, `ReviewCreateDto`, `ReviewUpdateDto` and `MovieActorCreateDto`.

Validation uses data annotations (`[Required]`, `[Range]`, `[MaxLength]`), for example:
- Movie title is required (max 150 characters), year between 1888 and 2026, duration between 1 and 1000
- Review rating between 1 and 5
- `ActorId` must be 1 or higher and `Role` is required (max 100 characters) when linking an actor with a role

## Business rules
The rules live in the service layer (`Movie.Services`):
- A movie title must be unique. This is checked on create, update and patch, and a movie does not conflict with itself when it is updated.
- A movie must be linked to an existing genre when it is created or updated.
- A movie can have at most 10 reviews, or at most 5 if it is more than 20 years old.
- An actor cannot be linked to the same movie twice.
- A documentary cannot simultaneously have more than 10 actors and a budget over 1,000,000 (`DocumentaryRules`). This is checked when linking an actor to a movie (`ActorService`), when updating a movie's genre (`PUT`), and when patching `/budget` (`PATCH`).
- A budget cannot be negative (checked in `PATCH`).

## Error handling
Services throw `NotFoundException`, `BadRequestException` and `ConflictException` (in `Movie.Core.Exceptions`). A global exception handler (`IExceptionHandler`, in `MovieApi`) turns them into `ProblemDetails` responses:
```json
{
  "title": "Conflict",
  "status": 409,
  "detail": "A movie with title: The Two Towers already exists"
}
```
Other exceptions are not handled by it and result in a `500` response.

## Status codes
- **200 OK:** successful `GET`
- **201 Created:** resource created (`POST`)
- **204 No Content:** successful `PUT`, `PATCH` or `DELETE`, or actor linked to a movie
- **400 Bad Request:** validation errors, an invalid patch document, or a broken business rule (for example a genre that does not exist)
- **404 Not Found:** the movie, actor or review does not exist
- **406 Not Acceptable:** the `Accept` header asks for a format the API cannot return (the response body is empty)
- **409 Conflict:** duplicate movie title, or the actor is already linked to the movie

## Tests
`Movie.Services.Tests` contains unit tests for the service layer. `IUnitOfWork` and the repositories are replaced with Moq mocks, so no database is needed. The tests cover `MovieService.CreateMovieAsync`: a title that already exists, a genre that does not exist, and a valid movie. Run them with Test Explorer or `dotnet test`.

## Known limitations
- Concurrency conflicts (`DbUpdateConcurrencyException`) are not handled specially and result in a `500`.
- The `406` response has no `ProblemDetails` body, because it is created by the framework before the controllers run.
- The review limit for old movies uses the current year, so it depends on the date the API runs.
- In `PATCH`, the year validation uses `DateTime.UtcNow.Year`, while data annotations on `MovieCreateDto`/`MovieUpdateDto` use a fixed max year (`2026`).

## Not implemented
- Filtering movies by actor name (`?actor=`)
- Reports with LINQ queries (`ReportsController`)
- Director and Country relations, and many-to-many genres (a movie has exactly one genre)
- The background service that removes old reviews (optional in the assignment)
- AutoMapper (mapping is done manually in the services)
- Seeding through `Extensions/SeedData` (`HasData` is used instead)
