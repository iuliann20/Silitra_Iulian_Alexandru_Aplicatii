using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Events.Product.IntegrationEvents;
using PaymentService.Domain.Repositories;
using PaymentService.Infrastructure.Messaging.RabbitMQ;

namespace PaymentService.Infrastructure.Messaging.Consumers
{
    public sealed class ProductUpdatedConsumer : RabbitMqConsumerBase<ProductUpdatedIntegrationEvent>
    {
        public ProductUpdatedConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<ProductUpdatedConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => "product-service-exchange";
        protected override string QueueName => "payment-product-updated";
        protected override string RoutingKey => "product.updated";

        protected async override Task ProcessMessageAsync(ProductUpdatedIntegrationEvent message, CancellationToken cancellationToken)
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
                StockQuantity = 0
            }, cancellationToken);
            await uow.SaveChangesAsync(cancellationToken);
        }
    }
}
