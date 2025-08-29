using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Commands.Profiles.UpdateProfile
{
    public sealed record UpdateProfileCommand(Guid UserId, string? FirstName, string? LastName, string? Phone) : ICommand;
}
