using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Movie.Core.Dtos;
using Movie.Core.Paging;

namespace Movie.Service.Contracts
{
	public interface IMovieService
	{
		Task<PagedResult<MovieDto>> GetMoviesAsync(PagingParameters paging, string? genre, int? year);
		Task<MovieDto> GetMovieByIdAsync(int id);
		Task<MovieDetailDto> GetMovieDetailsAsync(int id);
		Task UpdateMovieAsync(int id, MovieUpdateDto updateMovieDto);
		Task<MovieDto> CreateMovieAsync(MovieCreateDto movieCreateDto);
		Task DeleteMovieAsync(int id);
		Task PatchMovieAsync(int id, JsonPatchDocument<MoviePatchDto> patchDocument);
	}
}
