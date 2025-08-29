using RabbitMQ.Client;

namespace OrderService.Infrastructure.Messaging.RabbitMQ
{
    public interface IRabbitMqConnectionFactory
    {
        IConnection CreateConnection();
    }
}
