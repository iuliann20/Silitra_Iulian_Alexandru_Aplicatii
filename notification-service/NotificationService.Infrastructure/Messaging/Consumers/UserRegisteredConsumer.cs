using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Events.User.IntegrationEvents;
using NotificationService.Domain.Repositories;
using NotificationService.Infrastructure.Messaging.RabbitMQ;

namespace NotificationService.Infrastructure.Messaging.Consumers
{
    public sealed class UserRegisteredConsumer : RabbitMqConsumerBase<UserRegisteredIntegrationEvent>
    {
        public UserRegisteredConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<UserRegisteredConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => "user-service-exchanged";

        protected override string QueueName => "notification-user-registered";
        protected override string RoutingKey => "user-registered";

        protected async override Task ProcessMessageAsync(UserRegisteredIntegrationEvent message, CancellationToken cancellationToken)
        {
            using var scope = ServiceProvider.CreateScope();
            var _profiles = scope.ServiceProvider.GetRequiredService<IUserProfileRepository>();
            var _notifications = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
            var _uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            await _profiles.UpsertAsync(new UserProfile
            {
                UserId = message.UserId,
                Email = message.Email,
                FullName = message.FullName,
                IsActive = true,
                LastUpdatedUtc = DateTime.UtcNow
            }, cancellationToken);

            var model = System.Text.Json.JsonSerializer.Serialize(new Dictionary<string, string>
            {
                ["FullName"] = message.FullName,
                ["Email"] = message.Email
            });

            var n = Notification.Enqueue(message.UserId, message.Email, "user_registered", model, correlationId: $"user:{message.UserId}");
            await _notifications.AddAsync(n, cancellationToken);

            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
