using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProductService.Domain.Events.Order.IntegrationEvents;
using ProductService.Domain.Repositories;
using ProductService.Infrastructure.Messaging.RabbitMQ;

namespace ProductService.Infrastructure.Messaging.Consumers
{
    public sealed class OrderCancelledConsumer: RabbitMqConsumerBase<OrderCancelledIntegrationEvent>
    {
        public OrderCancelledConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<OrderCancelledConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => "order-service-exchanged";

        protected override string QueueName => "product-order-cancelled";
        protected override string RoutingKey => "order-cancelled";
        protected async override Task ProcessMessageAsync(OrderCancelledIntegrationEvent message, CancellationToken cancellationToken)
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
                        Logger.LogError("Product {ProductId} not found for cancelled order {OrderId}", item.ProductId, message.OrderId);
                    }

                    product.AdjustStock(+item.Quantity);
                }

                await _uow.SaveChangesAsync(cancellationToken);
                Logger.LogInformation("OrderCancelled processed: {OrderId}", message.OrderId);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to process OrderCancelled event for order {OrderId}", message.OrderId);
            }
        }
    }
}
