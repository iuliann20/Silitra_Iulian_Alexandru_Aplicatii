using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PaymentService.Domain.Events.Order.IntegrationEvents;
using PaymentService.Domain.Repositories;
using PaymentService.Infrastructure.Messaging.RabbitMQ;

namespace PaymentService.Infrastructure.Messaging.Consumers
{
    public sealed class OrderCancelledConsumer : RabbitMqConsumerBase<OrderCancelledIntegrationEvent>
    {
        private readonly IPaymentRepository _payments;
        private readonly IUnitOfWork _uow;
        private readonly ILogger<OrderCancelledConsumer> _logger;

        public OrderCancelledConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger<OrderCancelledConsumer> logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => "order-service-exchange";
        protected override string QueueName => "payment-order-cancelled";
        protected override string RoutingKey => "order-cancelled";

        protected async override Task ProcessMessageAsync(OrderCancelledIntegrationEvent message, CancellationToken cancellationToken)
        {
            using var scope = ServiceProvider.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IPaymentRepository>();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var order = await _payments.GetByOrderIdAsync(message.OrderId, cancellationToken);
            if (order is null) return;

            try
            {
                order.Cancel("Order cancelled");
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch { }

            Logger.LogInformation("Payment cancelled for order {OrderId}", message.OrderId);
        }
    }
}
