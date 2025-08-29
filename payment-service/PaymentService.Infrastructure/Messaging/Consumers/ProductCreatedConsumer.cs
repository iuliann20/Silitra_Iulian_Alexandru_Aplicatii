using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Events.Product.IntegrationEvents;
using PaymentService.Domain.Repositories;
using PaymentService.Infrastructure.Messaging.RabbitMQ;

namespace PaymentService.Infrastructure.Messaging.Consumers
{
    public sealed class ProductCreatedConsumer : RabbitMqConsumerBase<ProductCreatedIntegrationEvent>
    {
        public ProductCreatedConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<ProductCreatedConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => "product-service-exchange";
        protected override string QueueName => "payment-product-created";
        protected override string RoutingKey => "product.created";

        protected async override Task ProcessMessageAsync(ProductCreatedIntegrationEvent message, CancellationToken cancellationToken)
        {
            using var scope = ServiceProvider.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IProductSnapshotRepository>();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            await repo.UpsertAsync(new ProductSnapshot
            {
                ProductId = message.ProductId,
                Name = message.Name,
                Price = message.Price,
                IsActive = message.IsActive,
                StockQuantity = message.StockQuantity,
                LastUpdatedUtc = DateTime.UtcNow
            }, cancellationToken);

            await uow.SaveChangesAsync(cancellationToken);
        }
    }
}
