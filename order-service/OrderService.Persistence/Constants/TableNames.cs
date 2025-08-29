namespace OrderService.Persistence.Constants
{
    internal static class TableNames
    {
        internal const string Orders = nameof(Orders);
        internal const string OrderItems = nameof(OrderItems);
        internal const string ProductSnapshots = nameof(ProductSnapshots);
        internal const string OutboxMessages = nameof(OutboxMessages);
    }
}
