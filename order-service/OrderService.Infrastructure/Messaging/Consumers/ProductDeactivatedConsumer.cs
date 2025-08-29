using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OrderService.Domain.Events.IntegrationEvents;
using OrderService.Domain.Repositories;
using OrderService.Infrastructure.Messaging.RabbitMQ;

namespace OrderService.Infrastructure.Messaging.Consumers
{
    public sealed class ProductDeactivatedConsumer : RabbitMqConsumerBase<ProductDeactivatedIntegrationEvent>
    {
        public ProductDeactivatedConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<ProductDeactivatedConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => "product-service-exchange";
        protected override string QueueName => "order-product-deactivated";
        protected override string RoutingKey => "product.deactivated";

        protected async override Task ProcessMessageAsync(ProductDeactivatedIntegrationEvent message, CancellationToken cancellationToken)
        {
            using var scope = ServiceProvider.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IProductSnapshotRepository>();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var productSnapshot = await repo.GetByProductIdAsync(message.ProductId, cancellationToken);

            if (productSnapshot is null) return;

            productSnapshot.IsActive = false;

            productSnapshot.LastUpdatedUtc = DateTime.UtcNow;

            await uow.SaveChangesAsync(cancellationToken);
        }
    }
}
