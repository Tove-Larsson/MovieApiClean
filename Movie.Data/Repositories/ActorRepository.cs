using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;
using Movie.Core.Paging;

namespace Movie.Data.Repositories
{
	internal class ActorRepository(MovieApiContext context) : IActorRepository
	{
		public void Add(Actor actor)
		{
			context.Actors.Add(actor);
		}

		public async Task<bool> AnyAsync(int id)
		{
			return await context.Actors.AnyAsync(a => a.Id == id);
		}

		public async Task<PagedResult<Actor>> GetAllAsync(PagingParameters paging)
		{

			var totalItems = await context.Actors.CountAsync();

			var items = await context.Actors
				.OrderBy(a => a.Id)
				.Skip((paging.Page - 1) * paging.PageSize)
				.Take(paging.PageSize)
				.ToListAsync();

			return new PagedResult<Actor>
			{
				Data = items,
				Meta = new PagingMetaData
				{
					TotalItems = totalItems,
					CurrentPage = paging.Page,
					PageSize = paging.PageSize
				}
			};
		}

		public async Task<Actor?> GetAsync(int id)
		{
			return await context.Actors.SingleOrDefaultAsync(a => a.Id == id);
		}

		public void Remove(Actor actor)
		{
			context.Actors.Remove(actor);
		}

		public void Update(Actor actor)
		{
			context.Actors.Update(actor);
		}
	}
}
