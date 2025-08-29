using Microsoft.Extensions.Logging;
using NotificationService.Domain.Events.Payment.IntegrationEvents;
using NotificationService.Infrastructure.Messaging.RabbitMQ;

namespace NotificationService.Infrastructure.Messaging.Consumers
{
    public sealed class PaymentSucceededConsumer : RabbitMqConsumerBase<PaymentSucceededIntegrationEvent>
    {
        public PaymentSucceededConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<PaymentSucceededConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => throw new NotImplementedException();

        protected override string QueueName => throw new NotImplementedException();

        protected override Task ProcessMessageAsync(PaymentSucceededIntegrationEvent message, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
