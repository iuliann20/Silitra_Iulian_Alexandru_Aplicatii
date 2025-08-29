using ProductService.Domain.Enums;

namespace ProductService.Domain.Contracts.Responses
{
    public class ReviewAdminDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public int Rating { get; set; }        // 1..5
        public string? Comment { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public bool Approved { get; set; } 
    }
}
