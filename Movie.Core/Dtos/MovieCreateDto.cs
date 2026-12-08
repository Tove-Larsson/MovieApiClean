using System.ComponentModel.DataAnnotations;

namespace Movie.Core.Dtos
{
	public class MovieCreateDto
	{	
		[Required(ErrorMessage ="Please enter the Title of the movie")]
		[MinLength(1)]
		[MaxLength(150)]
		public string Title { get; set; }

		[Range(1888, 2026, ErrorMessage = "Year must be between 1888 and 2026")]
		public int Year { get; set; }

		[Range(1, int.MaxValue, ErrorMessage = "Please enter a valid genre id")]
		public int GenreId { get; set; }

		[Range(1, 1000)]
		public int Duration { get; set; }
	}
}
