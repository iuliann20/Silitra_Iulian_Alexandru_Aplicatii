using CartService.Domain.Primitives;

namespace CartService.Domain.Entities
{
    public sealed class ProductSnapshot : Entity
    {
        public ProductSnapshot() : base(Guid.NewGuid()) { }
        public Guid ProductId { get; set; }
        public string Name { get; set; } = default!;
        public Guid CategoryId { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public int StockQuantity { get; set; }
        public DateTime LastUpdatedUtc { get; set; } = DateTime.UtcNow;
    }
}
