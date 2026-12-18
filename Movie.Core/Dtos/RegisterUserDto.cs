using System.ComponentModel.DataAnnotations;


namespace Movie.Core.Dtos
{
	public class RegisterUserDto
	{
		[Required, EmailAddress]
		public string Email { get; set; } = null!;

		[Required]
		public string Password { get; set; } = null!;

		public string? FullName { get; set; }
	}
}
