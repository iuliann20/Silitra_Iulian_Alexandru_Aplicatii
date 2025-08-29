using MassTransit;
using Microsoft.Extensions.Logging;
using OrderService.Domain.Events.IntegrationEvents;
using OrderService.Domain.Repositories;

namespace OrderService.Infrastructure.Messaging.Consumers
{
    public sealed class PaymentFailedConsumer : IConsumer<PaymentFailedIntegrationEvent>
    {
        private readonly IOrderRepository _orders;
        private readonly IUnitOfWork _uow;
        private readonly ILogger<PaymentFailedConsumer> _logger;

        public PaymentFailedConsumer(IOrderRepository orders, IUnitOfWork uow, ILogger<PaymentFailedConsumer> logger)
        {
            _orders = orders; _uow = uow; _logger = logger;
        }

        public async Task Consume(ConsumeContext<PaymentFailedIntegrationEvent> context)
        {
            var msg = context.Message;

            var order = await _orders.GetByIdAsync(msg.OrderId, context.CancellationToken);

            if (order is null) return;

            order.Cancel($"Payment failed: {msg.Reason}");

            await _uow.SaveChangesAsync(context.CancellationToken);

            _logger.LogInformation("Order {OrderId} CANCELLED due to payment failure", msg.OrderId);
        }
    }
}
