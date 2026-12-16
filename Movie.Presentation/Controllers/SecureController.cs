using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Movie.Presentation.Controllers
{
	[ApiController]
	[ApiVersion("1.0")]
	[ApiVersion("2.0")]
	[Authorize]
	[Route("api/v{version:apiVersion}/[controller]")]
	public class SecureController : ControllerBase
	{
		[HttpGet]
		public IActionResult GetSecureData()
		{
			var userName = User.FindFirst(ClaimTypes.Name)?.Value;
			return Ok(new
			{
				Message = $"Congratulations {userName}, you have reached a secure endpoint!" });
			}
	}
}
