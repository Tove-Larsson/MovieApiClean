
namespace Movie.Core.Models
{
	public class MovieActor
	{
		public int MovieId { get; set; }
		public VideoMovie Movie { get; set; } = null!;
		public int ActorId { get; set; }
		public Actor Actor { get; set; } = null!;
		public string? Role { get; set; }
	}
}
