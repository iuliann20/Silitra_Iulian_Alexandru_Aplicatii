using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PaymentService.Domain.Events.Product.IntegrationEvents;
using PaymentService.Domain.Repositories;
using PaymentService.Infrastructure.Messaging.RabbitMQ;

namespace PaymentService.Infrastructure.Messaging.Consumers
{
    public sealed class ProductDeactivatedConsumer : RabbitMqConsumerBase<ProductDeactivatedIntegrationEvent>
    {
        public ProductDeactivatedConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<ProductDeactivatedConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => "product-service-exchange";
        protected override string QueueName => "payment-product-deactivated";
        protected override string RoutingKey => "product.deactivated";

        protected async override Task ProcessMessageAsync(ProductDeactivatedIntegrationEvent message, CancellationToken cancellationToken)
        {
            using var scope = ServiceProvider.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IProductSnapshotRepository>();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var snapshot = await repo.GetByProductIdAsync(message.ProductId, cancellationToken);
            if (snapshot is null) return;
            snapshot.IsActive = false;
            snapshot.LastUpdatedUtc = DateTime.UtcNow;
            await uow.SaveChangesAsync(cancellationToken);
        }
    }
}
