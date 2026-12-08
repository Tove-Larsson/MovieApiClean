using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;
using Movie.Core.Paging;

namespace Movie.Data.Repositories
{
	internal class ReviewRepository(MovieApiContext context) : IReviewRepository
	{
		public void Add(Review review)
		{
			context.Reviews.Add(review);
		}

		public Task<bool> AnyAsync(int id)
		{
			return context.Reviews.AnyAsync(r => r.Id == id);
		}

		public async Task<PagedResult<Review>> GetAllAsync(PagingParameters paging)
		{
			var totalItems = await context.Reviews.CountAsync();

			var items = await context.Reviews
				.OrderBy(r => r.Id)
				.Skip((paging.Page - 1) * paging.PageSize)
				.Take(paging.PageSize)
				.ToListAsync();

			return new PagedResult<Review>
			{
				Data = items,
				Meta = new PagingMetaData
				{
					TotalItems = totalItems,
					CurrentPage = paging.Page,
					PageSize = paging.PageSize,
				}
			};
		}

		public async Task<Review?> GetAsync(int id)
		{
			return await context.Reviews.SingleOrDefaultAsync(r => r.Id == id);
		}

		public void Remove(Review review)
		{
			context.Reviews.Remove(review);
		}

		public void Update(Review review)
		{
			context.Reviews.Update(review);
		}

		public async Task<PagedResult<Review>> ByMovieAsync(int movieId, PagingParameters paging)
		{
			IQueryable<Review> query = context.Reviews.Where(r => r.MovieId == movieId);

			var totalItems = await query.CountAsync();

			var items = await query
				.OrderBy(r => r.Id)
				.Skip((paging.Page - 1) * paging.PageSize)
				.Take(paging.PageSize)
				.ToListAsync();

			return new PagedResult<Review>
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

		public Task<int> CountByMovieAsync(int movieId)
		{
			return context.Reviews.CountAsync(r => r.MovieId == movieId);
		}
	}
}
