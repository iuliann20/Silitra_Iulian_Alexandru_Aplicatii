namespace OrderService.Domain.Contracts.Response
{
    public sealed record OrderItemSnapshot(Guid ProductId, int Quantity);
}
