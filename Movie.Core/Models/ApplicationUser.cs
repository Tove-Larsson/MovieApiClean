using Microsoft.AspNetCore.Identity;


namespace Movie.Core.Models
{
	public class ApplicationUser : IdentityUser
	{
		public string? FullName { get; set; }
	}
}
