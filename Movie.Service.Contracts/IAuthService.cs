using Movie.Core.Dtos;


namespace Movie.Service.Contracts
{
	public interface IAuthService
	{
		Task<string?> LoginAsync(LoginDto loginDto);
	}
}
