namespace UserService.Contracts.Responses
{
    public sealed class UserCreatedResponse
    {
        public Guid Id { get; init; }
        public string Email { get; init; } = default!;
    }
}
