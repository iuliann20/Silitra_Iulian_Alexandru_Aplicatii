using CartService.Domain.Entities;
using CartService.Domain.Events.Product;
using CartService.Domain.Repositories;
using CartService.Infrastructure.Messaging.RabbitMQ;
using CartService.Persistence.UnitOfWork;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CartService.Infrastructure.Messaging.Consumers
{
    public sealed class ProductUpdatedRabbitMqConsumer : RabbitMqConsumerBase<ProductUpdatedIntegrationEvent>
    {
        protected override string ExchangeName => "product-service-exchange";
        protected override string QueueName => "cart-product-updated";
        protected override string RoutingKey => "product.updated";

        public ProductUpdatedRabbitMqConsumer(
            IServiceProvider serviceProvider,
            IRabbitMqConnectionFactory connectionFactory,
            ILogger<ProductUpdatedRabbitMqConsumer> logger)
            : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override async Task ProcessMessageAsync(ProductUpdatedIntegrationEvent message, CancellationToken cancellationToken)
        {
            using var scope = ServiceProvider.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IProductSnapshotRepository>();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            await repo.UpsertAsync(new ProductSnapshot
            {
                ProductId = message.ProductId,
                Name = message.Name,
                CategoryId = message.CategoryId,
                Price = message.Price,
                IsActive = message.IsActive,
                StockQuantity = 0, // Will be updated by stock events
                LastUpdatedUtc = DateTime.UtcNow
            }, cancellationToken);

            await uow.SaveChangesAsync(cancellationToken);
        }
    }
}