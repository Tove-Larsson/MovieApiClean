using Movie.Core.Models;
using Movie.Core.Paging;


namespace Movie.Core.DomainContracts
{
	public interface IActorRepository
	{
		Task<PagedResult<Actor>> GetAllAsync(PagingParameters paging);
		Task<Actor?> GetAsync(int id);
		Task<bool> AnyAsync(int id);
		void Add(Actor actor);
		void Update(Actor actor);
		void Remove(Actor actor);
	}
}
