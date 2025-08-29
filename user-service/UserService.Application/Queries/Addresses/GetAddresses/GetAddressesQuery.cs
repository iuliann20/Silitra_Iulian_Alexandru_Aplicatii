using MediatR;
using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Queries.Addresses.GetAddresses
{
    public sealed record GetAddressesQuery(Guid UserId) : ICommand<List<AddressResponse>>;
}
