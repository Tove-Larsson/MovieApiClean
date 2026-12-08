

namespace Movie.Core.DomainContracts
{
	public interface IUnitOfWork
	{
		IMovieRepository Movies { get; }
		IActorRepository Actors { get; }
		IReviewRepository Reviews { get; }
		IGenreRepository Genres { get; }
		Task CompleteAsync();
	}
}
