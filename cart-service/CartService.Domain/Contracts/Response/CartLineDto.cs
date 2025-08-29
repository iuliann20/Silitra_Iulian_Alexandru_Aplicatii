namespace CartService.Domain.Contracts.Response
{
    public sealed record CartLineDto(Guid ProductId, int Quantity);
}
