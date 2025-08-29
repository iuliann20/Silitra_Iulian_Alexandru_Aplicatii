using MediatR;
using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Commands.Users.CreateUser
{
    public sealed record CreateUserCommand(string Email, string Password, string? FirstName, string? LastName, string? Phone)
    : ICommand<Guid>;
}
