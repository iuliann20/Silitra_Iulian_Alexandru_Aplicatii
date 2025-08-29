using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OrderService.Domain.Events.IntegrationEvents;
using OrderService.Domain.Repositories;
using OrderService.Infrastructure.Messaging.RabbitMQ;

namespace OrderService.Infrastructure.Messaging.Consumers
{
    public sealed class ProductStockAdjustedConsumer : RabbitMqConsumerBase<StockAdjustedIntegrationEvent>
    {
        public ProductStockAdjustedConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<ProductStockAdjustedConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => "product-service-exchange";
        protected override string QueueName => "order-stock-adjusted";
        protected override string RoutingKey => "stock.adjusted";

        protected async override Task ProcessMessageAsync(StockAdjustedIntegrationEvent message, CancellationToken cancellationToken)
        {
            using var scope = ServiceProvider.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IProductSnapshotRepository>();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var productSnapshot = await repo.GetByProductIdAsync(message.ProductId, cancellationToken);

            if (productSnapshot is null) return;

            productSnapshot.StockQuantity = message.NewStockQuantity;
            productSnapshot.LastUpdatedUtc = DateTime.UtcNow;

            await uow.SaveChangesAsync(cancellationToken);
        }
    }
}
