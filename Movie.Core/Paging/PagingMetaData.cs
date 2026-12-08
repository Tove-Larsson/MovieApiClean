

namespace Movie.Core.Paging
{
	public class PagingMetaData
	{
		public int TotalItems { get; set; }
		public int CurrentPage { get; set; }
		public int PageSize { get; set; }
		public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
	}
}
