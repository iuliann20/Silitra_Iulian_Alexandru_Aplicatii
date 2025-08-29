using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Commands.Addresses.CreateAddress
{
    public sealed record CreateAddressCommand(
    Guid UserId,
    string Street,
    string City,
    string ZipCode,
    string Country,
    bool IsDefault
) : ICommand<Guid>;
}
