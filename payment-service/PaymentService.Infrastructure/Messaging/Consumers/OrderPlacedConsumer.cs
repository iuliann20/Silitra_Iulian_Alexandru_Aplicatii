using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Events.Order.IntegrationEvents;
using PaymentService.Domain.Repositories;
using PaymentService.Infrastructure.Messaging.RabbitMQ;

namespace PaymentService.Infrastructure.Messaging.Consumers
{
    public sealed class OrderPlacedConsumer : RabbitMqConsumerBase<OrderPlacedIntegrationEvent>
    {

        public OrderPlacedConsumer(IServiceProvider serviceProvider, IRabbitMqConnectionFactory connectionFactory, ILogger logger) : base(serviceProvider, connectionFactory, logger)
        {
        }

        protected override string ExchangeName => "order-service-exchange";
        protected override string QueueName => "payment-order-placed";
        protected override string RoutingKey => "order-placed";

        protected async override Task ProcessMessageAsync(OrderPlacedIntegrationEvent message, CancellationToken cancellationToken)
        {
            using var scope = ServiceProvider.CreateScope();
            var _payments = scope.ServiceProvider.GetRequiredService<IPaymentRepository>();
            var _products = scope.ServiceProvider.GetRequiredService<IProductSnapshotRepository>();
            var _cfg = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var _uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var existing = await _payments.GetByOrderIdAsync(message.OrderId, cancellationToken);
            if (existing is not null) return;

            decimal amount = 0m;
            foreach (var item in message.Items)
            {
                var snap = await _products.GetByProductIdAsync(item.ProductId, cancellationToken);
                if (snap is null || !snap.IsActive) continue;
                amount += snap.Price * item.Quantity;
            }

            var currency = _cfg["Payments:DefaultCurrency"] ?? "RON";
            var payment = Payment.Create(message.OrderId, message.UserId, amount, currency, "Order payment");

            await _payments.AddAsync(payment, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            if (bool.TryParse(_cfg["Payments:AutoCaptureOnOrderPlaced"], out var auto) && auto)
            {
                payment.Succeed($"AUTO-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}");
                await _uow.SaveChangesAsync(cancellationToken);
                Logger.LogInformation("Auto-captured payment for order {OrderId}", message.OrderId);
            }
        }
    }
}
