using MassTransit;
using Microsoft.Extensions.Logging;
using NotificationService.Domain.Events.User.IntegrationEvents;
using NotificationService.Infrastructure.Messaging.RabbitMQ;

namespace NotificationService.Infrastructure.Messaging.Consumers
{
    public sealed class UserRoleChangedConsumer : RabbitMqConsumerBase<UserRoleChangedIntegrationEvent>
    {
        public UserRoleChangedConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<UserRoleChangedConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => throw new NotImplementedException();

        protected override string QueueName => throw new NotImplementedException();

        protected override Task ProcessMessageAsync(UserRoleChangedIntegrationEvent message, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
