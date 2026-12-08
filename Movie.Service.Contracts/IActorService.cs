using Movie.Core.Dtos;
using Movie.Core.Paging;


namespace Movie.Service.Contracts
{
	public interface IActorService
	{
		Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters paging);
		Task<ActorDto> GetActorByIdAsync(int id);
		Task UpdateActorAsync(int id, ActorUpdateDto actorUpdateDto);
		Task<ActorDto> CreateActorAsync(ActorCreateDto actorCreateDto);
		Task DeleteActorAsync(int id);
		Task AddActorToMovieAsync(int movieId, int actorId);
		Task AddMovieActorAsync(int movieId, MovieActorCreateDto movieActorCreateDto);
	}
}
