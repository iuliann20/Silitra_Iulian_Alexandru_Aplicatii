using RabbitMQ.Client;

namespace UserService.Infrastructure.Messaging.RabbitMQ
{
    public interface IRabbitMqConnectionFactory
    {
        IConnection CreateConnection();
    }
}
