namespace Movie.Core.Dtos
{
	public class MovieDto
	{
		public int Id { get; set; }
		public string Title { get; set; }
		public int Year { get; set; }

		public string Genre { get; set; }
		public int Duration { get; set; }
	}
}
