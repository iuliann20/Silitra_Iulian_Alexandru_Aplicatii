namespace UserService.Contracts.Requests
{
    public sealed class UpdateAddressRequest
    {
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
        public string ZipCode { get; set; } = default!;
        public string Country { get; set; } = default!;
    }
}
