

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Movie.Core.Models;

namespace Movie.Data.Data
{
	public class IdentitySeeder
	{
		public static async Task SeedAsync(IServiceProvider serviceProvider)
		{
			var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
			var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

			var roles = new[] { "Admin", "User" };

			foreach (var role in roles)
			{
				if (!await roleManager.RoleExistsAsync(role))
					await roleManager.CreateAsync(new ApplicationRole(role));
			}

			var adminEmail = "admin@localhost.com";
			var adminPassword = "Admin123";
			var adminUser = await userManager.FindByEmailAsync(adminEmail);

			if (adminUser == null)
			{
				adminUser = new ApplicationUser
				{
					UserName = adminEmail,
					Email = adminEmail,
					FullName = "Admin User",
					EmailConfirmed = true,
				};

				var result = await userManager.CreateAsync(adminUser, adminPassword);
				if (result.Succeeded)
				{
					await userManager.AddToRoleAsync(adminUser, "Admin");
				}
			}
		}
	}
}
