namespace UserService.Persistence.Constants
{
    internal static class TableNames
    {
        internal const string Users = nameof(Users);
        internal const string Roles = nameof(Roles);
        internal const string UserRoles = nameof(UserRoles);
        internal const string Addresses = nameof(Addresses);
        internal const string RefreshToken = nameof(RefreshToken);
        internal const string OutboxMessages = nameof(OutboxMessages);
    }
}
