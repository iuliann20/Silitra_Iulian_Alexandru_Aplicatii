namespace OrderService.Domain.Contracts.Response
{

    public sealed class AddressDto
    {
        public string FullName { get; init; } = default!;
        public string Phone { get; init; } = default!;
        public string Line1 { get; init; } = default!;
        public string? Line2 { get; init; }
        public string City { get; init; } = default!;
        public string Region { get; init; } = default!;
        public string PostalCode { get; init; } = default!;
        public string Country { get; init; } = default!;
    }
}
