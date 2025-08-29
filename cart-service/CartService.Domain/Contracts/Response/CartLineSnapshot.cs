namespace CartService.Domain.Contracts.Response
{
    public sealed record CartLineSnapshot(Guid ProductId, int Quantity);
}
