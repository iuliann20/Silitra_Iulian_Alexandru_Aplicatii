using Microsoft.EntityFrameworkCore;

namespace CartService.Persistence
{
    public partial class CartServiceDbContext : DbContext
    {
        public CartServiceDbContext(DbContextOptions<CartServiceDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder) =>
            modelBuilder.ApplyConfigurationsFromAssembly(AssemblyReference.Assembly);
    }
}
