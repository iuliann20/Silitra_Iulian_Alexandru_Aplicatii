using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Commands.Addresses.DeleteAddress
{
    public sealed record DeleteAddressCommand(Guid UserId, Guid AddressId) : ICommand;
}
