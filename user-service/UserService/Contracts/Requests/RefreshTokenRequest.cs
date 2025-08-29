namespace UserService.Contracts.Requests
{
    public sealed class RefreshTokenRequest
    {
        public Guid UserId { get; set; }
        public string RefreshToken { get; set; } = default!;
    }
}
