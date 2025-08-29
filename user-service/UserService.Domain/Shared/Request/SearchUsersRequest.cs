namespace UserService.Domain.Shared.Request
{
    public sealed class SearchUsersRequest
    {
        public string? Email { get; set; }
        public string? Name { get; set; }
        public bool? IsActive { get; set; }

        public DateTime? CreatedFromUtc { get; set; }
        public DateTime? CreatedToUtc { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;

        public string? SortBy { get; set; }
        public string? SortOrder { get; set; }
    }
}
