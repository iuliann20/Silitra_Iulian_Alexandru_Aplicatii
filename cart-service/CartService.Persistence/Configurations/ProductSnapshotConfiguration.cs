using CartService.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using CartService.Persistence.Constants;

namespace CartService.Persistence.Configurations
{
    internal sealed class ProductSnapshotConfiguration : IEntityTypeConfiguration<ProductSnapshot>
    {
        public void Configure(EntityTypeBuilder<ProductSnapshot> b)
        {
            b.ToTable(TableNames.ProductSnapshots);
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.ProductId).IsUnique();

            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            b.Property(x => x.CategoryId).IsRequired();
            b.Property(x => x.Price).HasColumnType("decimal(18,2)").IsRequired();
            b.Property(x => x.IsActive).IsRequired();
            b.Property(x => x.StockQuantity).IsRequired();
            b.Property(x => x.LastUpdatedUtc).IsRequired();
        }
    }
}
