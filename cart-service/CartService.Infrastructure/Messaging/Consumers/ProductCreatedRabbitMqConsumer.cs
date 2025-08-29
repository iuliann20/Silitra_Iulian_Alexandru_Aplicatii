using CartService.Domain.Entities;
using CartService.Domain.Events.Product;
using CartService.Domain.Repositories;
using CartService.Infrastructure.Messaging.RabbitMQ;
using CartService.Persistence.UnitOfWork;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CartService.Infrastructure.Messaging.Consumers
{
    public sealed class ProductCreatedRabbitMqConsumer : RabbitMqConsumerBase<ProductCreatedIntegrationEvent>
    {
        protected override string ExchangeName => "product-service-exchange";
        protected override string QueueName => "cart-product-created";
        protected override string RoutingKey => "product.created";

        public ProductCreatedRabbitMqConsumer(
            IServiceProvider serviceProvider,
            IRabbitMqConnectionFactory connectionFactory,
            ILogger<ProductCreatedRabbitMqConsumer> logger)
            : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override async Task ProcessMessageAsync(ProductCreatedIntegrationEvent message, CancellationToken cancellationToken)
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
                StockQuantity = message.StockQuantity,
                LastUpdatedUtc = DateTime.UtcNow
            }, cancellationToken);

            await uow.SaveChangesAsync(cancellationToken);
        }
    }
}
