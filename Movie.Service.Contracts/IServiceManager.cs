

namespace Movie.Service.Contracts
{
	public interface IServiceManager
	{
		IMovieService MovieService { get; }
		IActorService ActorService { get; }
		IReviewService ReviewService { get; }
		IAuthService AuthService { get; }
	}
}
