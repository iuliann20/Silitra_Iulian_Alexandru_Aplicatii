using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Events.Order.IntegrationEvents;
using NotificationService.Domain.Repositories;
using NotificationService.Infrastructure.Messaging.RabbitMQ;

namespace NotificationService.Infrastructure.Messaging.Consumers
{
    public sealed class OrderPlacedConsumer : RabbitMqConsumerBase<OrderPlacedIntegrationEvent>
    {
        public OrderPlacedConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<OrderPlacedConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => "order-service-exchanged";

        protected override string QueueName => "product-order-placed";
        protected override string RoutingKey => "order-placed";

        protected async override Task ProcessMessageAsync(OrderPlacedIntegrationEvent message, CancellationToken cancellationToken)
        {
            using var scope = ServiceProvider.CreateScope();
            var _profiles = scope.ServiceProvider.GetRequiredService<IUserProfileRepository>();
            var _notifs = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
            var _uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var profile = await _profiles.GetByUserIdAsync(message.UserId, cancellationToken);
            if (profile is null || !profile.IsActive) return;

            var model = System.Text.Json.JsonSerializer.Serialize(new Dictionary<string, string>
            {
                ["FullName"] = profile.FullName,
                ["OrderId"] = message.OrderId.ToString(),
                ["ItemsCount"] = message.Items.Count.ToString()
            });

            var n = Notification.Enqueue(message.UserId, profile.Email, "order_placed", model, correlationId: $"order:{message.OrderId}");
            await _notifs.AddAsync(n, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
