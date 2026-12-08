
namespace Movie.Core.Dtos
{
	public class MoviePatchDto
	{
		public string Title { get; set; }
		public int Year { get; set; }
		public int Duration { get; set; }
		public string? Synopsis { get; set; }
		public string? Language { get; set; }
		public int? Budget { get; set; }
	}
}
