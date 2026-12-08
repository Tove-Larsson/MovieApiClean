
namespace Movie.Core.Paging
{
	public class PagedResult<T>
	{
		public List<T> Data { get; set; } = [];

		public PagingMetaData Meta { get; set; } = new();
	}
}
