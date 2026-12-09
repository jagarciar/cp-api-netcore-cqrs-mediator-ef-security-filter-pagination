namespace OrderManagement.Application.DTOs
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages =>
    PageSize > 0
        ? (int)Math.Ceiling((double)TotalCount / PageSize)
        : 0;

        public PagedResult(List<T> items, int totalCount, int page, int pageSize)
        {
            Items = items ?? throw new ArgumentNullException(nameof(items));
            TotalCount = totalCount;
            Page = page;
            PageSize = pageSize;
        }
    }
}
