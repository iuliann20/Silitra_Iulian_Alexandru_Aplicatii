using MediatR;
using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Commands.Addresses.UpdateAddress
{
    public sealed record UpdateAddressCommand(
    Guid UserId,
    Guid AddressId,
    string Street,
    string City,
    string ZipCode,
    string Country
) : ICommand;
}
