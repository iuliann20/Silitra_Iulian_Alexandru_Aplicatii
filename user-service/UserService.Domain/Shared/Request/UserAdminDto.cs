namespace UserService.Domain.Shared.Request
{
    public sealed class UserAdminDto
    {
        public Guid Id { get; init; }
        public string Email { get; init; } = default!;
        public string? FirstName { get; init; }
        public string? LastName { get; init; }
        public string? Phone { get; init; }
        public DateTime CreatedAt { get; init; }
        public bool IsActive { get; init; }
    }
}
