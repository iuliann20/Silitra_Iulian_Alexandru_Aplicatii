using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Events.User.IntegrationEvents;
using NotificationService.Domain.Repositories;
using NotificationService.Infrastructure.Messaging.RabbitMQ;

namespace NotificationService.Infrastructure.Messaging.Consumers
{
    public sealed class UserUpdatedConsumer : RabbitMqConsumerBase<UserUpdatedIntegrationEvent>
    {
        public UserUpdatedConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<UserUpdatedConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => "user-service-exchanged";

        protected override string QueueName => "notification-user-updated";
        protected override string RoutingKey => "user-updated";

        protected async override Task ProcessMessageAsync(UserUpdatedIntegrationEvent message, CancellationToken cancellationToken)
        {
            using var scope = ServiceProvider.CreateScope();
            var _profiles = scope.ServiceProvider.GetRequiredService<IUserProfileRepository>();
            var _uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            await _profiles.UpsertAsync(new UserProfile
            {
                UserId = message.UserId,
                Email = message.Email,
                FullName = message.FullName,
                IsActive = true,
                LastUpdatedUtc = DateTime.UtcNow
            }, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
