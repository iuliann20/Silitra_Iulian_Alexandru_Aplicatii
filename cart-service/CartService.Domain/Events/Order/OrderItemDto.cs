namespace CartService.Domain.Events.Order
{
    public sealed record OrderItemDto(Guid ProductId, int Quantity);
}
