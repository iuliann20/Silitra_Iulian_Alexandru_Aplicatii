namespace CartService.Domain.Contracts.Request
{
    public sealed class GuestSetQuantityRequest
    {
        public string GuestKey { get; set; } = default!;
        public int Quantity { get; set; }
    }
}
