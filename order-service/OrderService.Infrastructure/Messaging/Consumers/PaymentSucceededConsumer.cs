using MassTransit;
using Microsoft.Extensions.Logging;
using OrderService.Domain.Events.IntegrationEvents;
using OrderService.Domain.Repositories;

namespace OrderService.Infrastructure.Messaging.Consumers
{
    public sealed class PaymentSucceededConsumer : IConsumer<PaymentSucceededIntegrationEvent>
    {
        private readonly IOrderRepository _orders;
        private readonly IUnitOfWork _uow;
        private readonly ILogger<PaymentSucceededConsumer> _logger;

        public PaymentSucceededConsumer(IOrderRepository orders, IUnitOfWork uow, ILogger<PaymentSucceededConsumer> logger)
        {
            _orders = orders; _uow = uow; _logger = logger;
        }

        public async Task Consume(ConsumeContext<PaymentSucceededIntegrationEvent> context)
        {
            var msg = context.Message;

            var order = await _orders.GetByIdAsync(msg.OrderId, context.CancellationToken);

            if (order is null) return;

            order.MarkPaid(msg.PaymentId);

            await _uow.SaveChangesAsync(context.CancellationToken);

            _logger.LogInformation("Order {OrderId} marked as PAID", msg.OrderId);
        }
    }
}
