using Microsoft.AspNetCore.Identity;


namespace Movie.Core.Models
{
	public class ApplicationRole : IdentityRole
	{
		public ApplicationRole() : base() { }
		public ApplicationRole(string rolename) : base(rolename) { }
	}
}
