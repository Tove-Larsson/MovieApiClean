

namespace Movie.Core.Models
{
	public class Genre
	{
		public int Id { get; set; }
		public string Name { get; set; }
		ICollection<VideoMovie> Movies { get; set; } = [];
	}
}
