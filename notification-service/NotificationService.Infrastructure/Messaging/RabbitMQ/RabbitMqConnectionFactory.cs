using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace NotificationService.Infrastructure.Messaging.RabbitMQ
{
    public sealed class RabbitMqConnectionFactory : IRabbitMqConnectionFactory, IDisposable
    {
        private readonly ConnectionFactory _connectionFactory;
        private readonly ILogger<RabbitMqConnectionFactory> _logger;
        private IConnection? _connection;
        private readonly object _lock = new();

        public RabbitMqConnectionFactory(IOptions<RabbitMqSettings> settings, ILogger<RabbitMqConnectionFactory> logger)
        {
            _logger = logger;
            var config = settings.Value;
            _connectionFactory = new ConnectionFactory
            {
                HostName = config.Host,
                UserName = config.Username,
                Password = config.Password,
                VirtualHost = config.VirtualHost,
                Port = config.Port,
                DispatchConsumersAsync = true
            };
            
            _logger.LogInformation("RabbitMQ connection factory configured for {Host}:{Port}", config.Host, config.Port);
        }

        public IConnection CreateConnection()
        {
            if (_connection?.IsOpen == true)
                return _connection;

            lock (_lock)
            {
                if (_connection?.IsOpen == true)
                    return _connection;

                _connection?.Dispose();
                
                try
                {
                    _logger.LogInformation("Creating new RabbitMQ connection to {Host}:{Port}", _connectionFactory.HostName, _connectionFactory.Port);
                    _connection = _connectionFactory.CreateConnection();
                    _logger.LogInformation("Successfully connected to RabbitMQ");
                    return _connection;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to connect to RabbitMQ at {Host}:{Port}", _connectionFactory.HostName, _connectionFactory.Port);
                    throw;
                }
            }
        }

        public void Dispose()
        {
            _connection?.Dispose();
        }
    }
}
