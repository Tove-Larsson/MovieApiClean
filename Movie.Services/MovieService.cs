using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson.Exceptions;
using Movie.Core.DomainContracts;
using Movie.Core.Dtos;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Core.Paging;
using Movie.Service.Contracts;

namespace Movie.Services
{
	public class MovieService(IUnitOfWork unitOfWork) : IMovieService
	{
		public async Task<MovieDto> CreateMovieAsync(MovieCreateDto movieCreateDto)
		{
			var genreExists = await unitOfWork.Genres.AnyAsync(movieCreateDto.GenreId);

			if (!genreExists)
			{
				throw new BadRequestException($"The genre with id {movieCreateDto.GenreId} does not exist, please enter a valid Genre id");
			}

			if (await unitOfWork.Movies.TitleExistsAsync(movieCreateDto.Title))
			{
				throw new ConflictException($"A movie with title: {movieCreateDto.Title} already exists");
			}

			var entity = new VideoMovie
			{
				Title = movieCreateDto.Title,
				Year = movieCreateDto.Year,
				GenreId = movieCreateDto.GenreId,
				Duration = movieCreateDto.Duration
			};

			unitOfWork.Movies.Add(entity);
			await unitOfWork.CompleteAsync();

			// Fetch the movie again so the genre comes with it (GetAsync includes Genre)
			var movie = await unitOfWork.Movies.GetAsync(entity.Id)
				?? throw new NotFoundException("No movie was found");

			return ToDto(movie);
		}

		public async Task DeleteMovieAsync(int id)
		{
			var movie = await unitOfWork.Movies.GetAsync(id)
				?? throw new NotFoundException($"No movie was found with id {id}");

			unitOfWork.Movies.Remove(movie);
			await unitOfWork.CompleteAsync();
		}

		public async Task<MovieDto> GetMovieByIdAsync(int id)
		{
			var movie = await unitOfWork.Movies.GetAsync(id)
				?? throw new NotFoundException($"No movie was found with id {id}");

			return ToDto(movie);
		}

		public async Task<MovieDetailDto> GetMovieDetailsAsync(int id)
		{
			var movie = await unitOfWork.Movies.GetWithDetailsAsync(id)
				?? throw new NotFoundException($"No movie was found with id {id}");

			return new MovieDetailDto
			{
				Synopsis = movie.MovieDetails?.Synopsis,
				Language = movie.MovieDetails?.Language,
				Budget = movie.MovieDetails?.Budget,
				Movie = ToDto(movie),
				Actors = movie.MovieActors.Select(ma => new ActorDto
				{
					Id = ma.Actor.Id,
					Name = ma.Actor.Name,
					BirthYear = ma.Actor.BirthYear,
				}).ToList(),
				Reviews = movie.Reviews.Select(r => new ReviewDto
				{
					Id = r.Id,
					ReviewerName = r.ReviewerName,
					Comment = r.Comment,
					Rating = r.Rating
				}).ToList()
			};
		}

		public async Task<PagedResult<MovieDto>> GetMoviesAsync(PagingParameters paging, string? genre, int? year)
		{
			var movies = await unitOfWork.Movies.GetAllAsync(paging, genre, year);

			return new PagedResult<MovieDto>
			{
				Data = movies.Data.Select(ToDto).ToList(),
				Meta = movies.Meta
			};
		}

		public async Task UpdateMovieAsync(int id, MovieUpdateDto updateMovieDto)
		{
			// Details + actors are needed for the documentary rule
			var entity = await unitOfWork.Movies.GetWithDetailsAsync(id)
				?? throw new NotFoundException($"No movie was found with id {id}");

			var genre = await unitOfWork.Genres.GetAsync(updateMovieDto.GenreId)
				?? throw new BadRequestException($"The genre with id {updateMovieDto.GenreId} does not exist, please enter a valid Genre id");

			if (await unitOfWork.Movies.TitleExistsAsync(updateMovieDto.Title, id))
			{
				throw new ConflictException($"A movie with title: {updateMovieDto.Title} already exists");
			}

			DocumentaryRules.Validate(genre.Name, entity.MovieActors.Count, entity.MovieDetails?.Budget);

			entity.Title = updateMovieDto.Title;
			entity.Year = updateMovieDto.Year;
			entity.GenreId = updateMovieDto.GenreId;
			entity.Duration = updateMovieDto.Duration;

			await unitOfWork.CompleteAsync();
		}

		public async Task PatchMovieAsync(int id, JsonPatchDocument<MoviePatchDto> patchDocument)
		{
			var movie = await unitOfWork.Movies.GetWithDetailsAsync(id)
				?? throw new NotFoundException($"No movie was found with id {id}");

			var dto = ApplyPatchToDto(movie, patchDocument);

			await ValidatePatchedMovieAsync(movie, dto, id, patchDocument);

			ApplyPatchedValuesToMovie(movie, dto, patchDocument);

			await unitOfWork.CompleteAsync();
		}

		private static MovieDto ToDto(VideoMovie movie) => new()
		{
			Id = movie.Id,
			Title = movie.Title,
			Year = movie.Year,
			Genre = movie.Genre.Name,
			Duration = movie.Duration
		};

		private static MoviePatchDto ApplyPatchToDto(
			VideoMovie movie, JsonPatchDocument<MoviePatchDto> patchDocument)
		{
			var dto = new MoviePatchDto
			{
				Title = movie.Title,
				Year = movie.Year,
				Duration = movie.Duration,
				Synopsis = movie.MovieDetails?.Synopsis,
				Language = movie.MovieDetails?.Language,
				Budget = movie.MovieDetails?.Budget
			};

			try
			{
				patchDocument.ApplyTo(dto);
			}
			catch (JsonPatchException ex)
			{
				throw new BadRequestException($"The patch document is invalid: {ex.Message}");
			}

			return dto;
		}

		private async Task ValidatePatchedMovieAsync(
			VideoMovie movie, MoviePatchDto dto, int id, JsonPatchDocument<MoviePatchDto> patchDocument)
		{
			if (string.IsNullOrWhiteSpace(dto.Title) || dto.Title.Length > 150)
			{
				throw new BadRequestException("Title is required and can be at most 150 characters.");
			}

			if (dto.Year < 1888 || dto.Year > DateTime.UtcNow.Year)
			{
				throw new BadRequestException($"Year must be between 1888 and {DateTime.UtcNow.Year}.");
			}

			if (dto.Duration < 1 || dto.Duration > 1000)
			{
				throw new BadRequestException("Duration must be between 1 and 1000.");
			}

			if (dto.Budget < 0)
			{
				throw new BadRequestException("Budget cannot be negative.");
			}

			// Only check the documentary rule when budget is part of the patch,
			// so an already invalid movie can still have other fields patched
			if (HasOperationOnPath(patchDocument, "budget"))
			{
				DocumentaryRules.Validate(movie.Genre.Name, movie.MovieActors.Count, dto.Budget);
			}

			if (await unitOfWork.Movies.TitleExistsAsync(dto.Title, id))
			{
				throw new ConflictException($"A movie with title: {dto.Title} already exists");
			}
		}

		private static void ApplyPatchedValuesToMovie(
			VideoMovie movie, MoviePatchDto dto, JsonPatchDocument<MoviePatchDto> patchDocument)
		{
			movie.Title = dto.Title;
			movie.Year = dto.Year;
			movie.Duration = dto.Duration;

			bool touchesSynopsis = HasOperationOnPath(patchDocument, "synopsis");
			bool touchesLanguage = HasOperationOnPath(patchDocument, "language");
			bool touchesBudget = HasOperationOnPath(patchDocument, "budget");

			if (!touchesSynopsis && !touchesLanguage && !touchesBudget)
			{
				return;
			}

			movie.MovieDetails ??= new MovieDetails();

			if (touchesSynopsis)
			{
				movie.MovieDetails.Synopsis = dto.Synopsis ?? string.Empty;
			}

			if (touchesLanguage)
			{
				movie.MovieDetails.Language = dto.Language ?? string.Empty;
			}

			if (touchesBudget)
			{
				movie.MovieDetails.Budget = dto.Budget;
			}
		}

		private static bool HasOperationOnPath(
			JsonPatchDocument<MoviePatchDto> patchDocument, string propertyName) =>
			patchDocument.Operations.Any(op => op.path.TrimStart('/').Equals(propertyName, StringComparison.OrdinalIgnoreCase));
	}
}