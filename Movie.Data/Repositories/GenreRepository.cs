using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;

namespace Movie.Data.Repositories
{
	internal class GenreRepository(MovieApiContext context) : IGenreRepository
	{
		public async Task<bool> AnyAsync(int id)
		{
			return await context.Genres.AnyAsync(g => g.Id == id);
		}

		public async Task<Genre?> GetAsync(int id)
		{
			return await context.Genres.FirstOrDefaultAsync(g => g.Id == id);
		}
	}
}
