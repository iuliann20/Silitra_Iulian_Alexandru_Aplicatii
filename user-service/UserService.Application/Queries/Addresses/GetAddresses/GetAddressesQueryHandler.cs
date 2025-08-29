using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Repositories;
using UserService.Domain.Shared;

namespace UserService.Application.Queries.Addresses.GetAddresses
{
    public sealed class GetAddressesQueryHandler : ICommandHandler<GetAddressesQuery, List<AddressResponse>>
    {
        private readonly IAddressRepository _addresses;
        public GetAddressesQueryHandler(IAddressRepository addresses) => _addresses = addresses;

        public async Task<Result<List<AddressResponse>>> Handle(GetAddressesQuery request, CancellationToken cancellationToken)
        {
            var items = await _addresses.GetByUserAsync(request.UserId, cancellationToken);

            var addresses = items.Select(a => new AddressResponse
            {
                Id = a.Id,
                Street = a.Street,
                City = a.City,
                ZipCode = a.ZipCode,
                Country = a.Country,
                IsDefault = a.IsDefault
            }).ToList();

            return Result.Success(addresses);
        }
    }
}
