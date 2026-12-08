using Movie.Core.Models;
using Movie.Core.Paging;

namespace Movie.Core.DomainContracts
{
	public interface IReviewRepository
	{
		Task<PagedResult<Review>> GetAllAsync(PagingParameters paging);
		Task<Review?> GetAsync(int id);
		Task<bool> AnyAsync(int id);
		void Add(Review review);
		void Update(Review review);
		void Remove(Review review);
		Task<PagedResult<Review>> ByMovieAsync(int movieId, PagingParameters paging);
		Task<int> CountByMovieAsync(int movieId);

	}
}
