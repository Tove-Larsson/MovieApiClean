using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;
using Movie.Core.Paging;

namespace Movie.Data.Repositories
{
	internal class MovieRepository(MovieApiContext context) : IMovieRepository
	{
		public void Add(VideoMovie movie)
		{
			context.Movies.Add(movie);
		}

		public Task<bool> AnyAsync(int id)
		{
			return context.Movies.AnyAsync(m => m.Id == id);
		}

		public async Task<PagedResult<VideoMovie>> GetAllAsync(PagingParameters paging, string? genre = null, int? year = null)
		{
			IQueryable<VideoMovie> query = context.Movies.Include(m => m.Genre);

			if (genre != null)
			{
				query = query.Where(m => m.Genre.Name.Contains(genre));
			}

			if (year.HasValue)
			{
				query = query.Where(m => m.Year == year);
			}

			var totalItems = await query.CountAsync();

			var items = await query
				.OrderBy(m => m.Id)
				.Skip((paging.Page - 1) * paging.PageSize)
				.Take(paging.PageSize)
				.ToListAsync();

			return new PagedResult<VideoMovie>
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

		public async Task<VideoMovie?> GetAsync(int id, bool includeActors = false)
		{
			IQueryable<VideoMovie> query = context.Movies.Include(m => m.Genre);

			if (includeActors)
			{
				query = query.Include(m => m.MovieActors);
			}

			return await query.FirstOrDefaultAsync(m => m.Id == id);
		}

		public void Remove(VideoMovie movie)
		{
			context.Movies.Remove(movie);
		}

		public void Update(VideoMovie movie)
		{
			context.Movies.Update(movie);
		}

		public async Task<VideoMovie?> GetWithDetailsAsync(int id)
		{
			var query = context.Movies
				.Include(m => m.Genre)
				.Include(m => m.MovieDetails)
				.Include(m => m.Reviews)
				.Include(m => m.MovieActors)
				.ThenInclude(ma => ma.Actor);

			return await query.FirstOrDefaultAsync(m => m.Id == id);
		}

		public Task<bool> TitleExistsAsync(string title, int? excludeId = null)
		{
			return context.Movies.AnyAsync(m => m.Title == title && m.Id != excludeId);
		}
	}
}
