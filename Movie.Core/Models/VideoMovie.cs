namespace Movie.Core.Models
{
	public class VideoMovie
	{
		public int Id {  get; set; }
		public string Title { get; set; }
		public int Year { get; set; }

		public int GenreId { get; set; }
		public Genre Genre { get; set; }
		public int Duration { get; set; }
		public MovieDetails? MovieDetails { get; set; }
		public ICollection<Review> Reviews { get; set; } = [];
		public List<MovieActor> MovieActors { get; set; } = [];
	}
}
