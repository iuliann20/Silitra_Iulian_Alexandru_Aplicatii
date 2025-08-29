namespace CartService.Domain.Contracts.Request
{
    public sealed class AddItemRequest
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
