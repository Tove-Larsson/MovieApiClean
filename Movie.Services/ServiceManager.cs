using Movie.Core.DomainContracts;
using Movie.Service.Contracts;

namespace Movie.Services
{
	public class ServiceManager(IUnitOfWork unitOfWork) : IServiceManager
	{
		public IMovieService MovieService => new MovieService(unitOfWork);

		public IActorService ActorService => new ActorService(unitOfWork);

		public IReviewService ReviewService => new ReviewService(unitOfWork);
	}
}
