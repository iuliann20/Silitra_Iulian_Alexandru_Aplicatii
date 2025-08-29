namespace NotificationService.Infrastructure.Messaging.RabbitMQ
{
    public interface IRabbitMqPublisher
    {
        Task PublishAsync<T>(T message, string exchange, string routingKey = "", CancellationToken cancellationToken = default) where T : class;
    }
}
