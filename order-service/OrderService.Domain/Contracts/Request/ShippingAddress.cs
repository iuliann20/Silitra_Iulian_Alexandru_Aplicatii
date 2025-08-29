namespace OrderService.Domain.Contracts.Request
{
    public sealed class ShippingAddress
    {
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Line1 { get; set; } = default!;
        public string? Line2 { get; set; }
        public string City { get; set; } = default!;
        public string Region { get; set; } = default!;
        public string PostalCode { get; set; } = default!;
        public string Country { get; set; } = default!;
    }
}
