using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Movie.Core.Dtos;
using Movie.Service.Contracts;


namespace Movie.Presentation.Controllers
{
	[ApiController]
	[ApiVersion("1.0")]
	[ApiVersion("2.0")]
	[Route("api/v{version:apiVersion}/[controller]")]
	public class AuthController : ControllerBase
	{
		private readonly IServiceManager _serviceManager;

		public AuthController(IServiceManager serviceManager)
		{
			_serviceManager = serviceManager;
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login(LoginDto loginDto)
		{
			var token = await _serviceManager.AuthService.LoginAsync(loginDto);

			if (token is null)
			{
				return Unauthorized("Invalid credentials.");
			}

			return Ok(new { Token = token });
		}

	}
}
