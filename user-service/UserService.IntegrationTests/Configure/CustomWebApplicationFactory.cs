using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserService.Domain.Repositories;
using UserService.Domain.Shared.Settings;
using UserService.Persistence;
using UserService.Persistence.UnitOfWork;

namespace UserService.IntegrationTests.Configure
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        public IConfiguration Configuration { get; set; }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((context, config) =>
            {
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

                Configuration = config.Build();
            });
            builder.ConfigureServices(services =>
            {
                var tokenManagement = Configuration.GetSection("TokenManagement").Get<TokenManagement>();
                services.AddSingleton(tokenManagement);

                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<UserServiceDbContext>));

                if (descriptor is not null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<UserServiceDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDatabase");
                });

                services.AddScoped<DbContext, UserServiceDbContext>();
            });
        }
    }
}
