namespace CartService.Domain.Contracts.Request
{
    public sealed class MergeCartRequest
    {
        public string GuestKey { get; set; } = default!;
    }
}
