using CartService.Domain.Events.Product;
using CartService.Domain.Repositories;
using CartService.Infrastructure.Messaging.RabbitMQ;
using CartService.Persistence.UnitOfWork;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CartService.Infrastructure.Messaging.Consumers
{
    public sealed class StockAdjustedRabbitMqConsumer : RabbitMqConsumerBase<StockAdjustedIntegrationEvent>
    {
        protected override string ExchangeName => "product-service-exchange";
        protected override string QueueName => "cart-stock-adjusted";
        protected override string RoutingKey => "stock.adjusted";

        public StockAdjustedRabbitMqConsumer(
            IServiceProvider serviceProvider,
            IRabbitMqConnectionFactory connectionFactory,
            ILogger<StockAdjustedRabbitMqConsumer> logger)
            : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override async Task ProcessMessageAsync(StockAdjustedIntegrationEvent message, CancellationToken cancellationToken)
        {
            using var scope = ServiceProvider.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IProductSnapshotRepository>();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var product = await repo.GetByProductIdAsync(message.ProductId, cancellationToken);
            if (product != null)
            {
                product.StockQuantity = message.NewStockQuantity;
                product.LastUpdatedUtc = DateTime.UtcNow;
                await uow.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
