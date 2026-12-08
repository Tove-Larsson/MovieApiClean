using Movie.Core.DomainContracts;

namespace Movie.Data.Repositories
{
	public class UnitOfWork(MovieApiContext context) : IUnitOfWork
	{
		public IMovieRepository Movies => new MovieRepository(context);

		public IActorRepository Actors => new ActorRepository(context);

		public IReviewRepository Reviews => new ReviewRepository(context);
		public IGenreRepository Genres => new GenreRepository(context);

		public Task CompleteAsync()
		{
			return context.SaveChangesAsync();
		}
	}
}
