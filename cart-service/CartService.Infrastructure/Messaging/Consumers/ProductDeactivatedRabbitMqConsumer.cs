using CartService.Domain.Events.Product;
using CartService.Domain.Repositories;
using CartService.Infrastructure.Messaging.RabbitMQ;
using CartService.Persistence.UnitOfWork;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CartService.Infrastructure.Messaging.Consumers
{
    public sealed class ProductDeactivatedRabbitMqConsumer : RabbitMqConsumerBase<ProductDeactivatedIntegrationEvent>
    {
        protected override string ExchangeName => "product-service-exchange";
        protected override string QueueName => "cart-product-deactivated";
        protected override string RoutingKey => "product.deactivated";

        public ProductDeactivatedRabbitMqConsumer(
            IServiceProvider serviceProvider,
            IRabbitMqConnectionFactory connectionFactory,
            ILogger<ProductDeactivatedRabbitMqConsumer> logger)
            : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override async Task ProcessMessageAsync(ProductDeactivatedIntegrationEvent message, CancellationToken cancellationToken)
        {
            using var scope = ServiceProvider.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IProductSnapshotRepository>();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var product = await repo.GetByProductIdAsync(message.ProductId, cancellationToken);
            if (product != null)
            {
                product.IsActive = false;
                product.LastUpdatedUtc = DateTime.UtcNow;
                await uow.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
