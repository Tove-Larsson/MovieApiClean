using Movie.Core.Models;
using Movie.Core.Paging;

namespace Movie.Core.DomainContracts
{
	public interface IMovieRepository
	{
		Task<PagedResult<VideoMovie>> GetAllAsync(PagingParameters paging, string? genre = null, int? year = null);
		Task<VideoMovie?> GetAsync(int id, bool includeActors = false);
		Task<bool> AnyAsync(int id);
		void Add(VideoMovie movie);
		void Update(VideoMovie movie);
		void Remove(VideoMovie movie);
		Task<VideoMovie?> GetWithDetailsAsync(int id);
		Task<bool> TitleExistsAsync(string title, int? excludeId = null);
	}
}
