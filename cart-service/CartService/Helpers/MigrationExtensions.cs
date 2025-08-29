using CartService.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CartService.Helpers
{
    public static class MigrationExtensions
    {
        public static void ApplyMigrations(this IApplicationBuilder app)
        {
            using IServiceScope scope = app.ApplicationServices.CreateScope();
            using CartServiceDbContext dbContext = scope.ServiceProvider.GetService<CartServiceDbContext>();
            dbContext.Database.Migrate();
        }
    }
}
