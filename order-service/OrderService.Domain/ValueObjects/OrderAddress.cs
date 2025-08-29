namespace OrderService.Domain.ValueObjects
{
    public sealed class OrderAddress
    {
        private OrderAddress() { }

        public OrderAddress(string fullName, string phone, string line1, string? line2,
                            string city, string region, string postalCode, string country)
        {
            FullName = fullName; Phone = phone; Line1 = line1; Line2 = line2;
            City = city; Region = region; PostalCode = postalCode; Country = country;
        }

        public string FullName { get; private set; } = default!;
        public string Phone { get; private set; } = default!;
        public string Line1 { get; private set; } = default!;
        public string? Line2 { get; private set; }
        public string City { get; private set; } = default!;
        public string Region { get; private set; } = default!;
        public string PostalCode { get; private set; } = default!;
        public string Country { get; private set; } = default!;
    }
}
