using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Commands.Addresses.SetDefaultAddress
{
    public sealed record SetDefaultAddressCommand(Guid UserId, Guid AddressId) : ICommand;
}
