using RabbitMQ.Client;

namespace NotificationService.Infrastructure.Messaging.RabbitMQ
{
    public interface IRabbitMqConnectionFactory
    {
        IConnection CreateConnection();
    }
}
