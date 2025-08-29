namespace OrderService.Domain.Contracts.Response
{
    public sealed class OrderItemDto
    {
        public Guid ProductId { get; init; }
        public string ProductName { get; init; } = default!;
        public decimal UnitPrice { get; init; }
        public int Quantity { get; init; }
        public decimal LineTotal => UnitPrice * Quantity;
    }
}
