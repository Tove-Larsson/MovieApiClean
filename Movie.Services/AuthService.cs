using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Movie.Core.Configuration;
using Movie.Core.Dtos;
using Movie.Core.Models;
using Movie.Service.Contracts;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Movie.Services
{
	public class AuthService : IAuthService
	{
		private readonly JwtSettings _jwt;
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly RoleManager<ApplicationRole> _roleManager;

		public AuthService(
			IOptions<JwtSettings> options,
			UserManager<ApplicationUser> userManager,
			RoleManager<ApplicationRole> roleManager)
		{
			_jwt = options.Value;
			_userManager = userManager;
			_roleManager = roleManager;
		}

		public async Task<string?> LoginAsync(LoginDto loginDto)
		{
			var user = await _userManager.FindByNameAsync(loginDto.Username);

			if (user is null || !await _userManager.CheckPasswordAsync(user, loginDto.Password))
				return null;

			var roles = await _userManager.GetRolesAsync(user);

			var claims = new List<Claim>
			{
				new(ClaimTypes.NameIdentifier, user.Id),
				new(ClaimTypes.Name, user.UserName!)
			};
			
			claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret));
			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

			var token = new JwtSecurityToken(
				issuer: _jwt.Issuer,
				audience: _jwt.Audience,
				claims: claims,
				expires: DateTime.UtcNow.AddMinutes(15),
				signingCredentials: creds);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}

		public async Task<IdentityResult> RegisterAsync(RegisterUserDto dto)
		{
			var user = new ApplicationUser
			{
				UserName = dto.Email,
				Email = dto.Email,
				FullName = dto.FullName
			};

			var result = await _userManager.CreateAsync(user, dto.Password);

			if (result.Succeeded && await _roleManager.RoleExistsAsync("User"))
			{
				await _userManager.AddToRoleAsync(user, "User");
			}

			return result;
		}
	}
}
