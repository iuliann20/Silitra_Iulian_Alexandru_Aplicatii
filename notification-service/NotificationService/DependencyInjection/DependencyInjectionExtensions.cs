using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using NotificationService.Application;
using NotificationService.Application.Behaviors;
using NotificationService.Domain.Repositories;
using NotificationService.Domain.Services;
using NotificationService.Domain.Shared;
using NotificationService.Domain.Shared.Settings;
using NotificationService.Helpers;
using NotificationService.Infrastructure.Outbox;
using NotificationService.Infrastructure.Services;
using NotificationService.Persistence;
using NotificationService.Persistence.Repositories;
using NotificationService.Persistence.UnitOfWork;
using Serilog;
using Serilog.Sinks.Elasticsearch;
using System.Text;
using AssemblyReference = NotificationService.Application.AssemblyReference;
using NotificationService.Infrastructure.Messaging.MassTransitConfig;
namespace NotificationService.DependencyInjection
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddAplication(this IServiceCollection services)
        {
            services.AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(AssemblyReference.Assembly);
                config.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            return services;
        }

        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            string? connectionString = configuration.GetConnectionString("Database");

            Ensure.NotNullOrWhiteSpace(connectionString);
            var encryption = new AESEncryptionService();

            services.AddDbContext<NotificationServiceDbContext>((sp, optionsBuilder) =>
            {
                optionsBuilder.UseSqlServer(encryption.Decrypt(connectionString));
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IEmailTemplateRepository, EmailTemplateRepository>();
            services.AddScoped<IUserProfileRepository, UserProfileRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();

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
                var dbContext = scope.ServiceProvider.GetRequiredService<NotificationServiceDbContext>();

                dbContext.Database.Migrate();
            }
            return serviceProvider;
        }

        public static IServiceCollection RegisterServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<IAESEncryptionService, AESEncryptionService>();
            services.AddSingleton<ITemplateRenderer, SimpleTemplateRenderer>();
            services.AddMessaging(configuration);
            services.AddHostedService<OutboxDispatcher>();
            services.AddHostedService<NotificationDispatcher>();
            services.AddSingleton<IEmailSender, SmtpEmailSender>();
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
                        Title = $"NotificationService Module API {description.ApiVersion}",
                        Version = description.ApiVersion.ToString(),
                        Description = "API folosit pentru aplicatia de NotificationService.",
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
