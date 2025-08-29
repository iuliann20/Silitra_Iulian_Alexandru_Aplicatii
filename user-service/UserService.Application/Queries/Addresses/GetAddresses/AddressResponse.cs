namespace UserService.Application.Queries.Addresses.GetAddresses
{
    public sealed class AddressResponse
    {
        public Guid Id { get; init; }
        public string Street { get; init; } = default!;
        public string City { get; init; } = default!;
        public string ZipCode { get; init; } = default!;
        public string Country { get; init; } = default!;
        public bool IsDefault { get; init; }
    }
}
