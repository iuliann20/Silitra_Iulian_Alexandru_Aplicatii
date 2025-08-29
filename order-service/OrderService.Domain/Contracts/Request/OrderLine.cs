namespace OrderService.Domain.Contracts.Request
{
    public sealed class OrderLine
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
