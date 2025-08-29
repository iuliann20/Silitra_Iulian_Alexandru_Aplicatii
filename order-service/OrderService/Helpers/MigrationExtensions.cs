using Microsoft.EntityFrameworkCore;
using OrderService.Persistence;

namespace OrderService.Helpers
{
    public static class MigrationExtensions
    {
        public static void ApplyMigrations(this IApplicationBuilder app)
        {
            using IServiceScope scope = app.ApplicationServices.CreateScope();
            using OrderServiceDbContext dbContext = scope.ServiceProvider.GetService<OrderServiceDbContext>();
            dbContext.Database.Migrate();
        }
    }
}
