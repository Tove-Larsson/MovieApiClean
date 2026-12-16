using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Movie.Core.Configuration;
using Movie.Core.Dtos;
using Movie.Service.Contracts;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Movie.Services
{
	public class AuthService : IAuthService
	{
		private readonly JwtSettings _jwt;

		public AuthService(IOptions<JwtSettings> options) => _jwt = options.Value;

		public Task<string?> LoginAsync(LoginDto loginDto)
		{
			// Hardcoded for now
			if (loginDto.Username != "admin" || loginDto.Password != "hemligt")
				return Task.FromResult<string?>(null);

			var claims = new List<Claim>
		{
			new(ClaimTypes.Name, loginDto.Username),
			new(ClaimTypes.Role, "Admin")
		};

			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret));
			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

			var token = new JwtSecurityToken(
				issuer: _jwt.Issuer,
				audience: _jwt.Audience,
				claims: claims,
				expires: DateTime.UtcNow.AddMinutes(15),
				signingCredentials: creds);

			return Task.FromResult<string?>(new JwtSecurityTokenHandler().WriteToken(token));
		}
	}
}
