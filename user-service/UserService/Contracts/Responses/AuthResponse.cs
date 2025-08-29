namespace UserService.Contracts.Responses
{
    public sealed class AuthResponse
    {
        public string AccessToken { get; init; } = default!;
        public DateTime AccessTokenExpiresAtUtc { get; init; }
        public string RefreshToken { get; init; } = default!;
        public DateTime RefreshTokenExpiresAtUtc { get; init; }
    }
}
