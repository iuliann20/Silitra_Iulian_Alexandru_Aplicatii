namespace CartService.Domain.Contracts.Request
{
    public sealed class GuestAddItemRequest
    {
        public string GuestKey { get; set; } = default!;
        public Guid ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
