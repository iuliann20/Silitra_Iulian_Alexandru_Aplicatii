using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OrderService.Domain.Entities;
using OrderService.Domain.Events.IntegrationEvents;
using OrderService.Domain.Repositories;
using OrderService.Infrastructure.Messaging.RabbitMQ;

namespace OrderService.Infrastructure.Messaging.Consumers
{
    public sealed class ProductUpdatedConsumer : RabbitMqConsumerBase<ProductUpdatedIntegrationEvent>
    {
        public ProductUpdatedConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<ProductUpdatedConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => "product-service-exchange";
        protected override string QueueName => "order-product-updated";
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
