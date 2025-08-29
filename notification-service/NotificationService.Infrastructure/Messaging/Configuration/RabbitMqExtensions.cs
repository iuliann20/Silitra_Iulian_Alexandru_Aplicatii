using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NotificationService.Infrastructure.Messaging.RabbitMQ;
using ProductService.Infrastructure.Messaging.Consumers;

namespace NotificationService.Infrastructure.Messaging.Configuration
{
    public static class RabbitMqExtensions
    {
        public static IServiceCollection AddRabbitMqMessaging(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<RabbitMqSettings>(options =>
            {
                var section = configuration.GetSection("RabbitMq");
                options.Host = section["Host"] ?? "localhost";
                options.Username = section["Username"] ?? "guest";
                options.Password = section["Password"] ?? "guest";
                options.VirtualHost = section["VirtualHost"] ?? "/";
                options.Port = int.TryParse(section["Port"], out var port) ? port : 5672;
            });

            services.AddSingleton<IRabbitMqConnectionFactory, RabbitMqConnectionFactory>();
            services.AddScoped<IRabbitMqPublisher, RabbitMqPublisher>();

            services.AddHostedService<OrderCancelledConsumer>();
            services.AddHostedService<OrderPlacedConsumer>();

            return services;
        }
    }
}
