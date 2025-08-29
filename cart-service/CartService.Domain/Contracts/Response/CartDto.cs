namespace CartService.Domain.Contracts.Response
{
    public sealed class CartDto
    {
        public Guid UserId { get; init; }
        public DateTime UpdatedAtUtc { get; init; }
        public IReadOnlyList<CartItemDto> Items { get; init; } = Array.Empty<CartItemDto>();
        public decimal Total => Items.Sum(i => i.LineTotal);
    }
}
