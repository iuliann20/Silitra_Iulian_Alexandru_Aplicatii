using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using Newtonsoft.Json;

namespace ProductService.Infrastructure.Messaging.RabbitMQ
{
    public abstract class RabbitMqConsumerBase<T> : BackgroundService where T : class
    {
        protected readonly IServiceProvider ServiceProvider;
        protected readonly IRabbitMqConnectionFactory ConnectionFactory;
        protected readonly ILogger Logger;

        protected abstract string ExchangeName { get; }
        protected abstract string QueueName { get; }
        protected virtual string RoutingKey => "";

        protected RabbitMqConsumerBase(
            IServiceProvider serviceProvider,
            IRabbitMqConnectionFactory connectionFactory,
            ILogger logger)
        {
            ServiceProvider = serviceProvider;
            ConnectionFactory = connectionFactory;
            Logger = logger;
        }

        protected abstract Task ProcessMessageAsync(T message, CancellationToken cancellationToken);

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                Logger.LogInformation("Starting RabbitMQ consumer for queue {QueueName}, exchange {ExchangeName}", QueueName, ExchangeName);
                
                using var connection = ConnectionFactory.CreateConnection();
                using var channel = connection.CreateModel();

                Logger.LogInformation("Connected to RabbitMQ for queue {QueueName}", QueueName);

                channel.ExchangeDeclare(ExchangeName, ExchangeType.Topic, durable: true);
                Logger.LogInformation("Declared exchange {ExchangeName}", ExchangeName);

                channel.QueueDeclare(QueueName, durable: true, exclusive: false, autoDelete: false);
                Logger.LogInformation("Declared queue {QueueName}", QueueName);

                channel.QueueBind(QueueName, ExchangeName, RoutingKey);
                Logger.LogInformation("Bound queue {QueueName} to exchange {ExchangeName}", QueueName, ExchangeName);

                channel.BasicQos(prefetchSize: 0, prefetchCount: 10, global: false);

                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.Received += async (model, ea) =>
                {
                    try
                    {
                        Logger.LogInformation("Received message on queue {QueueName}, Exchange: {Exchange}, RoutingKey: {RoutingKey}", 
                            QueueName, ea.Exchange, ea.RoutingKey);
                        
                        var body = ea.Body.ToArray();
                        var json = Encoding.UTF8.GetString(body);
                        
                        Logger.LogInformation("Message content: {MessageContent}", json);
                        
                        var message = JsonConvert.DeserializeObject<T>(json, new JsonSerializerSettings
                        {
                            TypeNameHandling = TypeNameHandling.None
                        });

                        if (message != null)
                        {
                            Logger.LogInformation("Successfully deserialized message of type {MessageType}", typeof(T).Name);
                            await ProcessMessageAsync(message, stoppingToken);
                            channel.BasicAck(ea.DeliveryTag, false);
                            Logger.LogInformation("Processed message from queue {QueueName}: {MessageType}", QueueName, typeof(T).Name);
                        }
                        else
                        {
                            Logger.LogWarning("Failed to deserialize message from queue {QueueName}", QueueName);
                            channel.BasicNack(ea.DeliveryTag, false, false);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "Error processing message from queue {QueueName}", QueueName);
                        channel.BasicNack(ea.DeliveryTag, false, true); // Requeue on error
                    }
                };

                channel.BasicConsume(QueueName, autoAck: false, consumer);

                Logger.LogInformation("RabbitMQ consumer started for queue {QueueName}", QueueName);

                while (!stoppingToken.IsCancellationRequested)
                {
                    await Task.Delay(1000, stoppingToken);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "RabbitMQ consumer error for queue {QueueName}", QueueName);
            }
        }
    }
}
