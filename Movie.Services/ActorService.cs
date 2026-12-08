using Movie.Core.DomainContracts;
using Movie.Core.Dtos;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Core.Paging;
using Movie.Service.Contracts;

namespace Movie.Services
{
	internal class ActorService(IUnitOfWork unitOfWork) : IActorService
	{
		public async Task AddActorToMovieAsync(int movieId, int actorId)
		{
			var movie = await unitOfWork.Movies.GetWithDetailsAsync(movieId);

			if (movie == null)
			{
				throw new NotFoundException($"No movie was found with id {movieId}");
			}

			var actor = await unitOfWork.Actors.GetAsync(actorId);

			if (actor == null)
			{
				throw new NotFoundException($"No actor was found with id {actorId}");
			}

			ValidateActorCanJoinMovie(movie, actor);

			var movieActor = new MovieActor
			{
				MovieId = movieId,
				ActorId = actorId
			};

			movie.MovieActors.Add(movieActor);
			await unitOfWork.CompleteAsync();
		}

		public async Task AddMovieActorAsync(int movieId, MovieActorCreateDto movieActorCreateDto)
		{
			var movie = await unitOfWork.Movies.GetWithDetailsAsync(movieId);

			if (movie == null)
			{
				throw new NotFoundException($"No movie was found with id {movieId}");
			}

			var actor = await unitOfWork.Actors.GetAsync(movieActorCreateDto.ActorId);

			if (actor == null)
			{
				throw new NotFoundException($"No actor was found with id {movieActorCreateDto.ActorId}");
			}

			ValidateActorCanJoinMovie(movie, actor);

			var movieActor = new MovieActor
			{
				MovieId = movieId,
				ActorId = movieActorCreateDto.ActorId,
				Role = movieActorCreateDto.Role
			};

			movie.MovieActors.Add(movieActor);
			await unitOfWork.CompleteAsync();
		}

		public async Task<ActorDto> CreateActorAsync(ActorCreateDto actorCreateDto)
		{
			var entity = new Actor
			{
				Name = actorCreateDto.Name,
				BirthYear = actorCreateDto.BirthYear,
			};

			unitOfWork.Actors.Add(entity);
			await unitOfWork.CompleteAsync();

			return new ActorDto
			{
				Id = entity.Id,
				Name = entity.Name,
				BirthYear = entity.BirthYear
			};
		}

		public async Task DeleteActorAsync(int id)
		{
			var actor = await unitOfWork.Actors.GetAsync(id);

			if (actor == null)
			{
				throw new NotFoundException($"No actor was found with id {id}");
			}

			unitOfWork.Actors.Remove(actor);
			await unitOfWork.CompleteAsync();
		}

		public async Task<ActorDto> GetActorByIdAsync(int id)
		{
			var entity = await unitOfWork.Actors.GetAsync(id);

			if (entity == null)
			{
				throw new NotFoundException($"No actor was found with id {id}");
			}

			return new ActorDto
			{
				Id = entity.Id,
				Name = entity.Name,
				BirthYear = entity.BirthYear
			};
		}

		public async Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters paging)
		{
			var actors = await unitOfWork.Actors.GetAllAsync(paging);

			var actorDtos = actors.Data
				.Select(a => new ActorDto
				{
					Id = a.Id,
					Name = a.Name,
					BirthYear = a.BirthYear
				})
				.ToList();

			return new PagedResult<ActorDto>
			{
				Data = actorDtos,
				Meta = actors.Meta
			};
		}

		public async Task UpdateActorAsync(int id, ActorUpdateDto actorUpdateDto)
		{
			var entity = await unitOfWork.Actors.GetAsync(id);

			if (entity == null)
			{
				throw new NotFoundException($"No actor was found with id {id}");
			}

			entity.Name = actorUpdateDto.Name;
			entity.BirthYear = actorUpdateDto.BirthYear;

			await unitOfWork.CompleteAsync();
		}

		private static void ValidateActorCanJoinMovie(VideoMovie movie, Actor actor)
		{
			if (movie.MovieActors.Any(ma => ma.ActorId == actor.Id))
			{
				throw new ConflictException(
					$"The actor {actor.Name} already exists on movie {movie.Title}");
			}

			DocumentaryRules.Validate(
				movie.Genre.Name,
				movie.MovieActors.Count + 1,
				movie.MovieDetails?.Budget);
		}
	}
}