using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Movie.Core.Configuration;
using Movie.Core.Models;
using Movie.Data;
using System.Text;

namespace MovieApi.Extensions
{
	public static class AuthExtensions
	{
		public static void ConfigureJwt(this IServiceCollection services, IConfiguration config)
		{
			var section = config.GetSection(JwtSettings.SectionName);
			services.Configure<JwtSettings>(section);

			var jwt = section.Get<JwtSettings>()
				?? throw new InvalidOperationException("JwtSettings saknas i konfigurationen.");

			services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
				.AddJwtBearer(options =>
				{
					options.TokenValidationParameters = new TokenValidationParameters
					{
						ValidateIssuer = true,
						ValidateAudience = true,
						ValidateLifetime = true,
						ValidateIssuerSigningKey = true,
						ValidIssuer = jwt.Issuer,
						ValidAudience = jwt.Audience,
						IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret))
					};
				});

			services.AddAuthorization();
		}

		public static void ConfigureIdentity(this IServiceCollection services)
		{
			services.AddIdentityCore<ApplicationUser>(options =>
			{
				options.Password.RequireDigit = true;
				options.Password.RequireLowercase = true;
				options.Password.RequireNonAlphanumeric = false;
				options.Password.RequireUppercase = true;
				options.Password.RequiredLength = 8;
			})
				.AddRoles<ApplicationRole>()
				.AddEntityFrameworkStores<MovieApiContext>()
				.AddDefaultTokenProviders();
		}
	}
}
