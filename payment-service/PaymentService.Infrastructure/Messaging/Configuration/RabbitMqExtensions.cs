using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PaymentService.Infrastructure.Messaging.Consumers;
using PaymentService.Infrastructure.Messaging.RabbitMQ;

namespace PaymentService.Infrastructure.Messaging.Configuration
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
            services.AddHostedService<ProductCreatedConsumer>();
            services.AddHostedService<ProductDeactivatedConsumer>();
            services.AddHostedService<ProductUpdatedConsumer>();
            services.AddHostedService<StockAdjustedConsumer>();

            return services;
        }
    }
}
