using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OrderService.Application.Behaviors;
using OrderService.Domain.Repositories;
using OrderService.Domain.Services;
using OrderService.Domain.Shared;
using OrderService.Domain.Shared.Settings;
using OrderService.Helpers;
using OrderService.Infrastructure.Messaging.Configuration;
using OrderService.Infrastructure.Outbox;
using OrderService.Infrastructure.Services;
using OrderService.Persistence;
using OrderService.Persistence.Repositories;
using OrderService.Persistence.UnitOfWork;
using System.Text;

namespace OrderService.DependencyInjection
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddAplication(this IServiceCollection services)
        {
            services.AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(Application.AssemblyReference.Assembly);
                config.AddOpenBehavior(typeof(ValidationBehavior<,>));
                services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            });

            return services;
        }

        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            string? connectionString = configuration.GetConnectionString("Database");

            Ensure.NotNullOrWhiteSpace(connectionString);
            var encryption = new AESEncryptionService();

            services.AddDbContext<OrderServiceDbContext>((sp, optionsBuilder) =>
            {
                optionsBuilder.UseSqlServer(encryption.Decrypt(connectionString));
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IProductSnapshotRepository, ProductSnapshotRepository>();

            return services;
        }

        public static IServiceCollection ConfigureAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var token = configuration.GetSection("TokenManagement").Get<TokenManagement>();

            var secret = Encoding.ASCII.GetBytes(token.Secret);

            services.AddAuthentication()
                .AddJwtBearer(cfg =>
                {
                    cfg.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(secret),
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true
                    };
                });

            services.AddAuthorization(options => { PoliciesHandler.SetPolicies(options); });

            return services;
        }

        public static IServiceProvider ConfigureLogging(this IServiceProvider services, IConfiguration configuration)
        {

            return services;
        }

        public static IServiceProvider DatabaseInitializer(this IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<OrderServiceDbContext>();

                dbContext.Database.Migrate();
            }
            return serviceProvider;
        }

        public static IServiceCollection RegisterServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<IAESEncryptionService, AESEncryptionService>();
            services.AddRabbitMqMessaging(configuration);
            services.AddHostedService<OutboxDispatcher>();
            return services;
        }

        public static IServiceCollection ConfigureVersioning(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                var provider = services.BuildServiceProvider().GetRequiredService<IApiVersionDescriptionProvider>();

                foreach (var description in provider.ApiVersionDescriptions)
                {
                    options.SwaggerDoc(description.GroupName, new OpenApiInfo
                    {
                        Title = $"OrderService Module API {description.ApiVersion}",
                        Version = description.ApiVersion.ToString(),
                        Description = "API folosit pentru aplicatia de OrderService.",
                        Contact = new OpenApiContact
                        {
                            Name = "Silitra Iulian",
                            Email = "silitra.iulian1997@gmail.com"
                        }
                    });
                }

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter a valid token",
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
                }
                });

                options.UseInlineDefinitionsForEnums();
            });
            services.AddApiVersioning(option =>
            {
                option.AssumeDefaultVersionWhenUnspecified = true;
                option.DefaultApiVersion = ApiVersion.Default;
                option.ReportApiVersions = true;
            }).AddApiExplorer(option =>
            {
                option.GroupNameFormat = "'v'VV";
                option.SubstituteApiVersionInUrl = true;
            });
            return services;
        }
    }
}
