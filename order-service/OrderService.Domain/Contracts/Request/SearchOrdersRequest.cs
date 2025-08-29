namespace OrderService.Domain.Contracts.Request
{
    public sealed class SearchOrdersRequest
    {
        public Guid? UserId { get; set; }
        public int? Status { get; set; } 
        public DateTime? FromUtc { get; set; }
        public DateTime? ToUtc { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
