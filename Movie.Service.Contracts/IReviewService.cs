using Movie.Core.Dtos;
using Movie.Core.Paging;

namespace Movie.Service.Contracts
{
	public interface IReviewService
	{
		Task<PagedResult<ReviewDto>> GetReviewsAsync(PagingParameters paging);
		Task<ReviewDto> GetReviewByIdAsync(int id);
		Task UpdateReviewAsync(int id, ReviewUpdateDto reviewUpdateDto);
		Task DeleteReviewAsync(int id);
		Task<PagedResult<ReviewDto>> GetReviewsForMovieAsync(int movieId, PagingParameters paging);
		Task<ReviewDto> CreateReviewForMovieAsync(int movieId, ReviewCreateDto reviewCreateDto);

	}
}
