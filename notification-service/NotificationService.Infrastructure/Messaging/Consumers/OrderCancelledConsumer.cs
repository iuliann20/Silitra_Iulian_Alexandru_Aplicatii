using Microsoft.Extensions.Logging;
using NotificationService.Domain.Events.Order.IntegrationEvents;
using NotificationService.Infrastructure.Messaging.RabbitMQ;

namespace NotificationService.Infrastructure.Messaging.Consumers
{
    public sealed class OrderCancelledConsumer : RabbitMqConsumerBase<OrderCancelledIntegrationEvent>
    {
        public OrderCancelledConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<OrderCancelledConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => "order-service-exchanged";

        protected override string QueueName => "notification-order-cancelled";
        protected override string RoutingKey => "order-cancelled";

        protected async override Task ProcessMessageAsync(OrderCancelledIntegrationEvent message, CancellationToken cancellationToken)
        {
            var model = System.Text.Json.JsonSerializer.Serialize(new Dictionary<string, string>
            {
                ["OrderId"] = message.OrderId.ToString()
            });

            await Task.CompletedTask;
        }
    }
}
