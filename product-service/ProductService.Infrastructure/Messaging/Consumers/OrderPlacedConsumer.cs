using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProductService.Domain.Events.Order.IntegrationEvents;
using ProductService.Domain.Repositories;
using ProductService.Infrastructure.Messaging.RabbitMQ;

namespace ProductService.Infrastructure.Messaging.Consumers
{
    public sealed class OrderPlacedConsumer: RabbitMqConsumerBase<OrderPlacedIntegrationEvent>
    {
        public OrderPlacedConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<OrderPlacedConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => "order-service-exchanged";

        protected override string QueueName => "product-order-Placed";
        protected override string RoutingKey => "order-placed";

        protected async override Task ProcessMessageAsync(OrderPlacedIntegrationEvent message, CancellationToken cancellationToken)
        {
            using var scope = ServiceProvider.CreateScope();
            var _products = scope.ServiceProvider.GetRequiredService<IProductRepository>();
            var _uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            try
            {
                foreach (var item in message.Items)
                {
                    var product = await _products.GetByIdAsync(item.ProductId, cancellationToken);
                    if (product == null)
                    {
                        Logger.LogError("Product {ProductId} not found for order {OrderId}", item.ProductId, message.OrderId);
                    }

                    product.AdjustStock(-item.Quantity);
                }

                await _uow.SaveChangesAsync(cancellationToken);
                Logger.LogInformation("OrderPlaced processed: {OrderId}", message.OrderId);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to process OrderPlaced event for order {OrderId}", message.OrderId);
            }
        }
    }
}
