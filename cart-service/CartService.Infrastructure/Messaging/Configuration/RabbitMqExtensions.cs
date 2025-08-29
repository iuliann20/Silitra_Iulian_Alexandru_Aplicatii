using CartService.Infrastructure.Messaging.Consumers;
using CartService.Infrastructure.Messaging.RabbitMQ;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CartService.Infrastructure.Messaging.Configuration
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

            services.AddHostedService<ProductCreatedRabbitMqConsumer>();
            services.AddHostedService<ProductUpdatedRabbitMqConsumer>();
            services.AddHostedService<StockAdjustedRabbitMqConsumer>();
            services.AddHostedService<ProductDeactivatedRabbitMqConsumer>();

            return services;
        }
    }
}
