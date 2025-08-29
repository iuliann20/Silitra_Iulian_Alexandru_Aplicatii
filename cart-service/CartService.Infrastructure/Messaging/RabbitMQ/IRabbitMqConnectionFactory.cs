using RabbitMQ.Client;

namespace CartService.Infrastructure.Messaging.RabbitMQ
{
    public interface IRabbitMqConnectionFactory
    {
        IConnection CreateConnection();
    }
}
