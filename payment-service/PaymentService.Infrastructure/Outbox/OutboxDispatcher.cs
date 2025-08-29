using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PaymentService.Domain.Events.Order.IntegrationEvents;
using PaymentService.Domain.Events.Payment.IntegrationEvents;
using PaymentService.Infrastructure.Messaging.RabbitMQ;
using PaymentService.Persistence;
using PaymentService.Persistence.Outbox;

namespace PaymentService.Infrastructure.Outbox
{
    public sealed class OutboxDispatcher : BackgroundService
    {
        private readonly IServiceProvider _sp;
        private readonly ILogger<OutboxDispatcher> _logger;

        public OutboxDispatcher(IServiceProvider sp, ILogger<OutboxDispatcher> logger)
        {
            _sp = sp; _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            const int batchSize = 50;

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _sp.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<PaymentServiceDbContext>();
                    var publisher = scope.ServiceProvider.GetRequiredService<IRabbitMqPublisher>();

                    var messages = await db.Set<OutboxMessage>()
                        .Where(m => m.ProcessedOnUtc == null)
                        .OrderBy(m => m.OccurredOnUtc)
                        .Take(batchSize)
                        .ToListAsync(stoppingToken);

                    foreach (var msg in messages)
                    {
                        try
                        {
                            var type = Type.GetType(msg.Type, throwOnError: true)!;
                            var obj = JsonConvert.DeserializeObject(msg.Content, type, new JsonSerializerSettings
                            {
                                TypeNameHandling = TypeNameHandling.All
                            })!;

                            var exchangeName = GetExchangeName(type);
                            await publisher.PublishAsync(obj, exchangeName, "", stoppingToken);

                            msg.ProcessedOnUtc = DateTime.UtcNow;
                            msg.Error = null;
                        }
                        catch (Exception ex)
                        {
                            msg.Error = ex.Message;
                            _logger.LogError(ex, "Failed to dispatch outbox message {Id}", msg.Id);
                        }
                    }

                    if (messages.Count > 0)
                        await db.SaveChangesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "OutboxDispatcher loop error");
                }

                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
        }

        private static string GetExchangeName(Type messageType)
        {
            return messageType.Name switch
            {
                nameof(PaymentFailedIntegrationEvent) => "payment-failed",
                nameof(PaymentSucceededIntegrationEvent) => "payment-succeeded",
                _ => messageType.Name.ToLowerInvariant()
            };
        }
    }
}
