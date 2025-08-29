namespace NotificationService.Domain.Contracts.Response
{
    public sealed record OrderItemDto(Guid ProductId, int Quantity);
}
