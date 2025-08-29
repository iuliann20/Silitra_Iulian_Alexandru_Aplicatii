using RabbitMQ.Client;

namespace ProductService.Infrastructure.Messaging.RabbitMQ
{
    public interface IRabbitMqConnectionFactory
    {
        IConnection CreateConnection();
    }
}
