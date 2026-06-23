namespace StudentEventManagementSystem.Core.DTOs
{
    /// <summary>
    /// Generic wrapper used to return paginated list results along with
    /// paging metadata to the client.
    /// </summary>
    public class PagedResultDto<T>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
        public IEnumerable<T> Items { get; set; } = new List<T>();
    }
}
