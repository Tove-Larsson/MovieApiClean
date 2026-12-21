# MovieApi

ASP.NET Core Web API (.NET 10) with Entity Framework Core and SQL Server. It started as Övning 3 (a single-project API) and was refactored into a layered architecture in Övning 5. The API manages movies, their details, genres, reviews and actors, supports API versioning (v1 and v2) and has authentication and role-based authorization with ASP.NET Core Identity and JWT (register and login endpoints, users and roles stored in the database).

## Tech stack

- ASP.NET Core Web API (controllers)
- Swagger UI (Swashbuckle) with one document per API version
- API versioning (Asp.Versioning.Mvc and Asp.Versioning.Mvc.ApiExplorer)
- JWT bearer authentication (Microsoft.AspNetCore.Authentication.JwtBearer and System.IdentityModel.Tokens.Jwt)
- ASP.NET Core Identity (Microsoft.AspNetCore.Identity.EntityFrameworkCore) for users, roles and password hashing
- Entity Framework Core (code first, migrations) and SQL Server
- JSON Patch (Microsoft.AspNetCore.JsonPatch.SystemTextJson)
- xUnit and Moq for unit tests

## Solution structure

```
MovieApi.slnx
├── MovieApi                  Startup: DI registration, API versioning, Swagger, Identity and JWT configuration (AuthExtensions), exception handler, request pipeline
├── Movie.Presentation        Controllers (HTTP requests and responses)
├── Movie.Service.Contracts   Service interfaces (IServiceManager, IMovieService, IActorService, IReviewService, IAuthService)
├── Movie.Services            Service implementations, business rules, ServiceManager, AuthService (register, login and JWT creation)
├── Movie.Core                Entities, ApplicationUser, ApplicationRole, DTOs, JwtSettings, repository and unit of work interfaces, paging, exceptions
├── Movie.Data                MovieApiContext (IdentityDbContext), repositories, UnitOfWork, IdentitySeeder, migrations, seed data
└── Movie.Services.Tests      Unit tests for the service layer
```

A request flows like this: Controller -> IServiceManager -> service -> IUnitOfWork -> repository -> DbContext

- Controllers only talk to IServiceManager. They have no reference to the DbContext or the unit of work, and Movie.Presentation does not reference Movie.Data.
- The controllers live in Movie.Presentation and are registered in MovieApi with AddApplicationPart.
- Services contain the business rules and map entities to DTOs manually (no AutoMapper).
- Movie.Core does not reference any other project.
- MovieApi is the composition root: it is the only project that registers the DbContext and UnitOfWork.
- UnitOfWork and ServiceManager are registered as scoped (one instance per request). They create repositories and services with new each time a property is read. This is cheap because they have no state of their own and all share the same DbContext. ServiceManager also receives IOptions<JwtSettings>, UserManager<ApplicationUser> and RoleManager<ApplicationRole>, which it passes on to AuthService.
- The movie entity is called VideoMovie to avoid a name clash with the Movie.* namespaces.

## Getting started

1. Clone the repository.
2. Check the connection string `MovieApiConnection` in `MovieApi/appsettings.json` and change it to match your SQL Server instance (database name: MovieDb).
3. Set the JWT secret in user secrets (see [Authentication and authorization](#authentication-and-authorization-identity-and-jwt)). The secret is not stored in the repository:
   ```
   dotnet user-secrets set "JwtSettings:Secret" "<a random string of at least 32 characters>" --project MovieApi
   ```
4. Apply the migrations. They live in Movie.Data, so both projects must be given. The migrations also create the Identity tables (AspNetUsers, AspNetRoles and so on):
   - Package Manager Console: Default project = Movie.Data, Startup project = MovieApi, then `Update-Database`
   - or `dotnet ef database update --project Movie.Data --startup-project MovieApi`
5. Run the MovieApi project. Swagger UI opens at https://localhost:7041/swagger (use the version dropdown to switch between v1 and v2), or test with Postman.
6. On startup the IdentitySeeder creates the roles Admin and User and one admin user if they do not exist (see [Identity](#identity)).

The database is seeded with HasData in MovieApiContext:

- Four genres: Sci-Fi (1), Fantasy (2), Drama (3) and Documentary (4)
- Three movies (The Lord of the Rings trilogy, all Fantasy) with details, reviews, actors and actor roles

## Data model

- **VideoMovie**: Id, Title, Year, GenreId, Duration. Has one optional MovieDetails, many Reviews and many Actors through MovieActor.
- **Genre**: Id, Name. One genre can have many movies, and every movie has exactly one genre.
- **MovieDetails**: Id, Synopsis, Language, Budget (1:1 with VideoMovie).
- **Review**: Id, ReviewerName, Comment, Rating (1:M with VideoMovie).
- **Actor**: Id, Name, BirthYear.
- **MovieActor**: MovieId, ActorId, Role (join entity for the N:M relation, composite key configured with Fluent API).
- **ApplicationUser**: extends IdentityUser with FullName. Stored in AspNetUsers.
- **ApplicationRole**: extends IdentityRole. Stored in AspNetRoles.

## API versioning

The API is versioned with the Asp.Versioning libraries. The version is part of the URL:

- `/api/v1/movies`
- `/api/v2/movies`

Supported versions: 1.0 and 2.0. The default version is 1.0.

- The version is read from the URL segment (UrlSegmentApiVersionReader), and the route template is `api/v{version:apiVersion}/[controller]`.
- ReportApiVersions is enabled, so responses include the `api-supported-versions` header.
- All controllers (Movies, Actors, Reviews, Auth and Secure) are available in both versions. An action without `[MapToApiVersion]` exists in both v1 and v2, so a client can switch version by only changing the number in the URL.
- Swagger has one document per version (`/swagger/v1/swagger.json` and `/swagger/v2/swagger.json`) and the Swagger UI has a dropdown to switch between them.

### What differs between v1 and v2

Only `GET /api/v{version}/movies/{id}` behaves differently. It is split into two actions in MoviesController (`[MapToApiVersion("1.0")]` and `[MapToApiVersion("2.0")]`). v2 returns MovieDtoV2, which extends MovieDto with a `durationText` field:

v1: `GET /api/v1/movies/1`

```json
{
  "id": 1,
  "title": "The Fellowship of the Ring",
  "year": 2001,
  "genre": "Fantasy",
  "duration": 178
}
```

v2: `GET /api/v2/movies/1`

```json
{
  "id": 1,
  "title": "The Fellowship of the Ring",
  "year": 2001,
  "genre": "Fantasy",
  "duration": 178,
  "durationText": "2h 58min"
}
```

The v2 difference is small on purpose. It demonstrates that two versions can live side by side with different response contracts. Adding a field would normally not need a new version, since it does not break existing clients.

## Authentication and authorization (Identity and JWT)

The API uses ASP.NET Core Identity to store users and roles in the database, and JWT bearer authentication to protect endpoints. A client registers, logs in with email and password, receives a token and sends it in the Authorization header. Endpoints are protected with `[Authorize]` and role checks.

### How it is built

The Identity and JWT parts follow the same layering as the rest of the solution:

| Project | What it contains |
|---|---|
| Movie.Core | `ApplicationUser` (IdentityUser with FullName), `ApplicationRole`, `JwtSettings` (Secret, Issuer, Audience), `LoginDto` and `RegisterUserDto` |
| Movie.Data | `MovieApiContext` (inherits `IdentityDbContext`) and `IdentitySeeder` |
| Movie.Service.Contracts | `IAuthService` (`LoginAsync`, `RegisterAsync`) and the `AuthService` property on `IServiceManager` |
| Movie.Services | `AuthService`: creates users with `UserManager`, checks the credentials, builds the claims and creates the signed token |
| Movie.Presentation | `AuthController` (register and login) and `SecureController` (protected example endpoint) |
| MovieApi | `AuthExtensions.ConfigureIdentity` and `ConfigureJwt` (token validation) and the Bearer security definition for Swagger |

`AuthController` only talks to `IServiceManager`, like the other controllers. All user and token logic lives in `AuthService`, which gets its settings through `IOptions<JwtSettings>` and uses `UserManager<ApplicationUser>` and `RoleManager<ApplicationRole>`.

### Identity

- Users are stored in AspNetUsers and roles in AspNetRoles (created by the AddIdentityTables migration).
- Passwords are hashed by Identity. Password rules: at least 8 characters, a digit, an uppercase letter and a lowercase letter (special characters are not required).
- The email is also used as the username.
- A user who registers gets the role User.
- IdentitySeeder runs on startup. It creates the roles Admin and User and one admin user if they do not exist, so it can be run many times without creating duplicates.

### Configuration

The JWT settings are bound to the `JwtSettings` class from the `JwtSettings` section of the configuration:

| Setting | Where it is stored | Value |
|---|---|---|
| Issuer | `appsettings.json` | `MovieApi` |
| Audience | `appsettings.json` | `MovieApiClients` |
| Secret | user secrets (not in the repository) | at least 32 characters (256 bits), required by HMAC-SHA256 |

```json
"JwtSettings": {
  "Issuer": "MovieApi",
  "Audience": "MovieApiClients"
}
```

The secret is kept out of `appsettings.json` so it is not committed to git. Set it once per machine (the user secrets id is already in the MovieApi project file):

```
dotnet user-secrets set "JwtSettings:Secret" "<a random string of at least 32 characters>" --project MovieApi
```

Without the secret, login and token validation will not work.

The token is validated for issuer, audience, lifetime and signing key (`ValidateIssuer`, `ValidateAudience`, `ValidateLifetime` and `ValidateIssuerSigningKey` are all on). In the request pipeline `UseAuthentication()` is placed before `UseAuthorization()`.

### The token

- Signed with HMAC-SHA256.
- Valid for 15 minutes.
- Contains the claims `nameidentifier` (user id), `name` and `role` (one per role the user has), plus issuer, audience and expiry.

### Registering and logging in

Register a user with `POST /api/v1/auth/register`:

```json
{
  "email": "user@example.com",
  "password": "Password1",
  "fullName": "Test User"
}
```

Response: 201 Created. If the registration fails (for example a weak password or an email that is already used), the response is 400 with the Identity errors.

Log in with `POST /api/v1/auth/login`. The email is used as the username:

```json
{
  "username": "user@example.com",
  "password": "Password1"
}
```

Response (200):

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

Wrong credentials give 401 Unauthorized.

A seeded admin user is created on startup (the password is set in IdentitySeeder):

| Username | Role |
|---|---|
| `<admin email from IdentitySeeder>` | Admin |

### Calling a protected endpoint

Send the token in the `Authorization` header:

```
Authorization: Bearer <token>
```

`GET /api/v1/secure` requires a valid token and answers with a message that contains the name from the token. Without a token, or with an invalid or expired one, the response is 401. If the token is valid but the user does not have the required role, the response is 403.

### Testing in Swagger UI

1. Run the API and open `/swagger`.
2. Call `POST /api/v1/auth/register` to create a user (or use the seeded admin).
3. Call `POST /api/v1/auth/login` with the same credentials and copy the token (without the quotation marks).
4. Click the **Authorize** button at the top right, paste the token and click Authorize. Do not type the word `Bearer`, Swagger adds it automatically.
5. Close the dialog and call `GET /api/v1/secure`. You should get 200 OK.
6. Call `POST /api/v1/movies`. With a User token the response is 403 and with an Admin token it is 201.
7. Click Authorize again and Logout to see the 401 response without a token.

The Authorize button applies to both API versions. It is added in `Program.cs` with `AddSecurityDefinition` and `AddSecurityRequirement`.

## Endpoints

All routes start with `/api/v{version}/`, where `{version}` is 1 or 2 (see API versioning above). The tables below show the route after the version.

The movie endpoints require a valid token. Reading movies works for any logged-in user, while creating, updating, patching and deleting movies requires the role Admin. `secure` requires authentication. The actor and review endpoints are currently open (no token needed).

### Auth

| Method | Route | Description |
|---|---|---|
| POST | `/api/v{version}/auth/register` | Register a new user (body: email, password and optional fullName). The user gets the role User |
| POST | `/api/v{version}/auth/login` | Log in and receive a JWT (body: username and password) |
| GET | `/api/v{version}/secure` | Protected example endpoint. Requires a valid JWT |

### Movies

| Method | Route | Description | Access |
|---|---|---|---|
| GET | `/api/v{version}/movies` | Paged list. Optional filters: `?genre=Fantasy&year=2001` (the genre filter matches the genre name) | Logged in |
| GET | `/api/v{version}/movies/{id}` | Get one movie (v2 also returns durationText) | Logged in |
| GET | `/api/v{version}/movies/{id}/details` | Movie with details, actors and reviews | Logged in |
| POST | `/api/v{version}/movies` | Create a movie (needs the id of an existing genre) | Admin |
| PUT | `/api/v{version}/movies/{id}` | Update a movie | Admin |
| PATCH | `/api/v{version}/movies/{id}` | Partially update a movie and its details (JSON Patch) | Admin |
| DELETE | `/api/v{version}/movies/{id}` | Delete a movie | Admin |

Example body for `POST /api/v1/movies` and `PUT /api/v1/movies/{id}`:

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
|---|---|---|
| GET | `/api/v{version}/actors` | Paged list |
| GET | `/api/v{version}/actors/{id}` | Get one actor |
| POST | `/api/v{version}/actors` | Create an actor |
| PUT | `/api/v{version}/actors/{id}` | Update an actor |
| DELETE | `/api/v{version}/actors/{id}` | Delete an actor |
| POST | `/api/v{version}/movies/{movieId}/actors/{actorId}` | Link an existing actor to a movie (no role) |
| POST | `/api/v{version}/movies/{movieId}/actors` | Link an existing actor to a movie with a role (body below) |

Example body for `POST /api/v1/movies/{movieId}/actors`:

```json
{
  "actorId": 4,
  "role": "Main antagonist"
}
```

### Reviews

| Method | Route | Description |
|---|---|---|
| GET | `/api/v{version}/movies/{movieId}/reviews` | Paged list of reviews for a movie |
| POST | `/api/v{version}/movies/{movieId}/reviews` | Add a review to a movie |
| GET | `/api/v{version}/reviews` | Paged list of all reviews (extra) |
| GET | `/api/v{version}/reviews/{id}` | Get one review (extra) |
| PUT | `/api/v{version}/reviews/{id}` | Update a review (extra) |
| DELETE | `/api/v{version}/reviews/{id}` | Delete a review |

## Paging

Every list endpoint accepts `page` (default 1) and `pageSize` (default 10, max 100). A pageSize above 100 is reduced to 100, and values below 1 are raised to 1.

`GET /api/v1/movies?page=2&pageSize=2`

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

`PATCH /api/v{version}/movies/{id}` updates a movie and its details in the same request. Send the header `Content-Type: application/json-patch+json` and a list of operations:

```json
[
  { "op": "replace", "path": "/title", "value": "New title" },
  { "op": "replace", "path": "/budget", "value": 5000 }
]
```

- Patchable paths: `/title`, `/year`, `/duration`, `/synopsis`, `/language` and `/budget`. The genre is changed with PUT.
- The patch is applied to a copy of the movie first. Field validation and business rules are checked on the result, and nothing is saved if a rule is broken.
- If the movie has no details yet, they are created when any of the details fields is patched. A missing synopsis or language becomes an empty string.
- An invalid patch document (for example an unknown path) results in 400.

## DTOs and validation

The API uses DTOs instead of exposing the entities: MovieDto, MovieDtoV2, MovieDetailDto, MovieCreateDto, MovieUpdateDto, MoviePatchDto, ActorDto, ActorCreateDto, ActorUpdateDto, ReviewDto, ReviewCreateDto, ReviewUpdateDto, MovieActorCreateDto, LoginDto and RegisterUserDto.

Validation uses data annotations (`[Required]`, `[Range]`, `[MaxLength]`), for example:

- Movie title is required (max 150 characters), year between 1888 and 2026, duration between 1 and 1000
- Review rating between 1 and 5
- ActorId must be 1 or higher and Role is required (max 100 characters) when linking an actor with a role
- Username and password are required when logging in
- Email (valid format) and password are required when registering. The password must also follow the Identity password rules (see [Identity](#identity))

PATCH does not use data annotations, because the patch is applied manually. Instead the service checks the patched values: the title is required (max 150 characters), the year is between 1888 and the current year, the duration is between 1 and 1000, and the budget is not negative.

## Business rules

The rules live in the service layer (Movie.Services):

- A movie title must be unique. This is checked on create, update and patch, and a movie does not conflict with itself when it is updated.
- A movie must be linked to an existing genre when it is created or updated.
- A movie can have at most 10 reviews, or at most 5 if it is more than 20 years old.
- An actor cannot be linked to the same movie twice.
- A documentary cannot have more than 10 actors, and its budget cannot be over 1,000,000. Breaking either limit breaks the rule (DocumentaryRules, which is shared by the services). It is checked:
  - when linking an actor to a movie (the actor count after adding is checked, together with the budget)
  - when updating a movie's genre with PUT (the new genre is checked against the movie's actors and budget)
  - when patching `/budget` (PATCH)
- A budget cannot be negative (checked in PATCH).

## Error handling

Services throw NotFoundException, BadRequestException and ConflictException (in Movie.Core.Exceptions). A global exception handler (IExceptionHandler, in MovieApi) turns them into ProblemDetails responses:

```json
{
  "title": "Conflict",
  "status": 409,
  "detail": "A movie with title: The Two Towers already exists"
}
```

Other exceptions are not handled by it and result in a 500 response.

A failed login is not an exception. `AuthController` returns 401 with a short message when `AuthService` finds no matching user or the password is wrong. A failed registration is not an exception either: `AuthController` returns 400 with the errors from Identity. A request to a protected endpoint with a missing, invalid or expired token is rejected by the authentication middleware with 401 before it reaches a controller. That response has an empty body, and the reason is given in the `WWW-Authenticate` header (for example `invalid_token`). A valid token without the required role gives 403, also with an empty body.

## Status codes

- 200 OK: successful GET, or a successful login
- 201 Created: resource created (POST), or a user registered
- 204 No Content: successful PUT, PATCH or DELETE, or actor linked to a movie
- 400 Bad Request: validation errors, an invalid patch document, a broken business rule (for example a genre that does not exist), or a failed registration (for example a weak password)
- 401 Unauthorized: wrong username or password at login, or a missing, invalid or expired token on a protected endpoint
- 403 Forbidden: the token is valid but the user does not have the required role (for example a User calling `POST /movies`)
- 404 Not Found: the movie, actor or review does not exist
- 406 Not Acceptable: the Accept header asks for a format the API cannot return (the response body is empty)
- 409 Conflict: duplicate movie title, or the actor is already linked to the movie

## API documentation

The API is documented with XML comments and shown in Swagger UI at `/swagger` (use the version dropdown to switch between v1 and v2). The Authorize button in Swagger UI is used to send the JWT (see [Authentication and authorization](#authentication-and-authorization-identity-and-jwt)).

- The controllers have XML comments: summary for a short description, remarks for longer explanations such as filters and business rules, param for parameters and response code for the status codes each endpoint can return.
- XML documentation is generated in Movie.Presentation (the controllers) with GenerateDocumentationFile. The warning CS1591 (missing XML comment) is turned off with NoWarn, so the XML file is still created without warnings for every undocumented member.
- The XML file is loaded into Swagger in Program.cs with IncludeXmlComments. The controllers live in a different project than Program.cs, so the file is located through the controllers' assembly instead of `Assembly.GetExecutingAssembly()`.

## Tests

Movie.Services.Tests contains unit tests for the service layer. IUnitOfWork and the repositories are replaced with Moq mocks, so no database is needed. The tests cover MovieService.CreateMovieAsync: a title that already exists, a genre that does not exist, and a valid movie. Run them with Test Explorer or `dotnet test`.

## Known limitations

- Concurrency conflicts (DbUpdateConcurrencyException) are not handled specially and result in a 500.
- The 406 response has no ProblemDetails body, because it is created by the framework before the controllers run.
- The review limit for old movies uses the current year, so it depends on the date the API runs.
- In PATCH, the year validation uses `DateTime.UtcNow.Year`, while data annotations on MovieCreateDto/MovieUpdateDto use a fixed max year (2026).
- API v2 only differs from v1 in one endpoint (`GET /movies/{id}`). The rest of the API is identical in both versions.
- The admin password is hard-coded in IdentitySeeder. This is only for the assignment and must be moved to user secrets or environment variables before real use.
- The JWT secret is read from user secrets, so a fresh clone needs the secret to be set before login works.
- The 401 and 403 responses from the authentication and authorization middleware have no ProblemDetails body.
- Tokens are not refreshed or revoked. A token stays valid for 15 minutes.

## Not implemented

- Authorization on the actor and review endpoints (only the movie endpoints use `[Authorize]` and role checks)
- Refresh tokens
- Unit tests for AuthService
- Filtering movies by actor name (`?actor=`)
- Reports with LINQ queries (ReportsController)
- Director and Country relations, and many-to-many genres (a movie has exactly one genre)
- The background service that removes old reviews (optional in the assignment)
- AutoMapper (mapping is done manually in the services)
- Seeding through Extensions/SeedData (HasData is used instead)
