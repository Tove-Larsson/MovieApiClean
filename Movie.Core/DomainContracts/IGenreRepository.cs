

using Movie.Core.Models;

namespace Movie.Core.DomainContracts
{
	public interface IGenreRepository
	{
		Task<bool> AnyAsync(int id);
		Task<Genre?> GetAsync(int id);
	}
}
