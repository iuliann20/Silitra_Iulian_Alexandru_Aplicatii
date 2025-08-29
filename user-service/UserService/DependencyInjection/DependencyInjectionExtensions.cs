using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;
using UserService.Application.Abstractions.Authentication;
using UserService.Application.Behaviors;
using UserService.Domain.Repositories;
using UserService.Domain.Services;
using UserService.Domain.Shared;
using UserService.Infrastructure.Authentication;
using UserService.Infrastructure.Outbox;
using UserService.Infrastructure.Services;
using UserService.Infrastructure.Startup;
using UserService.Persistence;
using UserService.Persistence.Interceptors;
using UserService.Persistence.Repositories;
using UserService.Persistence.UnitOfWork;
using AssemblyReference = UserService.Application.AssemblyReference;
using UserService.Infrastructure.Messaging.Configuration;

namespace UserService.DependencyInjection
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddAplication(this IServiceCollection services)
        {
            services.AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(AssemblyReference.Assembly);
                config.AddOpenBehavior(typeof(ValidationPipelineBehavior<,>));
            });

            return services;
        }

        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddTransient<IAuthenticationService, AuthenticationService>();
            services.AddTransient<IAESEncryptionService, AESEncryptionService>();
            services.AddScoped<IJwtProvider, JwtProvider>();
            services.AddScoped<IRefreshTokenService, RefreshTokenService>();
            services.AddHostedService<AdminDataSeederHostedService>();
            services.AddHostedService<OutboxDispatcher>();
            services.AddRabbitMqMessaging(configuration);

            return services;
        }

        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            string? connectionString = configuration.GetConnectionString("Database");
            var encryptionService = new AESEncryptionService();
            var conTest = encryptionService.Decrypt(connectionString);
            Ensure.NotNullOrWhiteSpace(connectionString);

            services.AddSingleton<UpdateAuditableEntitiesInterceptor>();

            services.AddDbContext<UserServiceDbContext>(
                (sp, optionsBuilder) => optionsBuilder.UseSqlServer(conTest));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IAddressRepository, AddressRepository>();
            services.AddMemoryCache();
            return services;
        }

        public static IServiceCollection ConfigureAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var issuer = configuration["Jwt:Issuer"];
            var audience = configuration["Jwt:Audience"];
            var signingKey = configuration["Jwt:SigningKey"];

            if (string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience) ||
                string.IsNullOrWhiteSpace(signingKey))
            {
                throw new InvalidOperationException("Missing Jwt config: Issuer/Audience/SigningKey");
            }

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = issuer,
                        ValidateAudience = true,
                        ValidAudience = audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(30),
                        RoleClaimType = ClaimTypes.Role,
                        NameClaimType = "sub"
                    };
                });

            services.AddAuthorization(options =>
            {
                options.AddPolicy("User", p =>
                {
                    p.RequireAuthenticatedUser();
                    p.RequireRole("User");
                });
                options.AddPolicy("Admin", p =>
                {
                    p.RequireAuthenticatedUser();
                    p.RequireRole("Admin");
                });
            });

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
                var dbContext = scope.ServiceProvider.GetRequiredService<UserServiceDbContext>();

                dbContext.Database.Migrate();
            }
            return serviceProvider;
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
                        Title = $"UserService Module API {description.ApiVersion}",
                        Version = description.ApiVersion.ToString(),
                        Description = "API folosit pentru aplicatia de UserService.",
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
