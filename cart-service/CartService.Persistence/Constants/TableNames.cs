namespace CartService.Persistence.Constants
{
    internal static class TableNames
    {
        internal const string Carts = nameof(Carts);
        internal const string CartItems = nameof(CartItems);
        internal const string OutboxMessages = nameof(OutboxMessages);
        internal const string ProductSnapshots = nameof(ProductSnapshots);
    }
}
