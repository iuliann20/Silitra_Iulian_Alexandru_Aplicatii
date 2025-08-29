using Microsoft.EntityFrameworkCore;
using PaymentService.Persistence;

namespace PaymentService.Helpers
{
    public static class MigrationExtensions
    {
        public static void ApplyMigrations(this IApplicationBuilder app)
        {
            using IServiceScope scope = app.ApplicationServices.CreateScope();
            using PaymentServiceDbContext dbContext = scope.ServiceProvider.GetService<PaymentServiceDbContext>();
            dbContext.Database.Migrate();
        }
    }
}
