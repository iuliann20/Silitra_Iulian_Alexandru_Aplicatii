using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using System.Text;
using Newtonsoft.Json;

namespace NotificationService.Infrastructure.Messaging.RabbitMQ
{
    public sealed class RabbitMqPublisher : IRabbitMqPublisher
    {
        private readonly IRabbitMqConnectionFactory _connectionFactory;
        private readonly ILogger<RabbitMqPublisher> _logger;

        public RabbitMqPublisher(IRabbitMqConnectionFactory connectionFactory, ILogger<RabbitMqPublisher> logger)
        {
            _connectionFactory = connectionFactory;
            _logger = logger;
        }

        public async Task PublishAsync<T>(T message, string exchange, string routingKey = "", CancellationToken cancellationToken = default) where T : class
        {
            try
            {
                using var connection = _connectionFactory.CreateConnection();
                using var channel = connection.CreateModel();

                channel.ExchangeDeclare(exchange, ExchangeType.Topic, durable: true);

                var json = JsonConvert.SerializeObject(message, new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.None
                });
                var body = Encoding.UTF8.GetBytes(json);

                var properties = channel.CreateBasicProperties();
                properties.Persistent = true;
                properties.ContentType = "application/json";
                properties.Type = typeof(T).Name;
                properties.MessageId = Guid.NewGuid().ToString();
                properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

                channel.BasicPublish(
                    exchange: exchange,
                    routingKey: routingKey,
                    basicProperties: properties,
                    body: body);

                _logger.LogInformation("Published message to exchange {Exchange} with routing key {RoutingKey}: {MessageType}", 
                    exchange, routingKey, typeof(T).Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to publish message to exchange {Exchange}: {MessageType}", exchange, typeof(T).Name);
                throw;
            }
        }
    }
}
