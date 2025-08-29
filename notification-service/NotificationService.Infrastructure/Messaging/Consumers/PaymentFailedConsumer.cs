using Microsoft.Extensions.Logging;
using NotificationService.Domain.Events.Payment.IntegrationEvents;
using NotificationService.Infrastructure.Messaging.RabbitMQ;

namespace NotificationService.Infrastructure.Messaging.Consumers
{
    public sealed class PaymentFailedConsumer : RabbitMqConsumerBase<PaymentFailedIntegrationEvent>
    {
        public PaymentFailedConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<PaymentFailedConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => throw new NotImplementedException();

        protected override string QueueName => throw new NotImplementedException();

        protected override Task ProcessMessageAsync(PaymentFailedIntegrationEvent message, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
