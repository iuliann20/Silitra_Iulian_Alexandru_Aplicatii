using CartService.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using CartService.Persistence.Constants;

namespace CartService.Persistence.Configurations
{
    internal sealed class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> b)
        {
            b.ToTable(TableNames.CartItems);
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedNever();

            b.Property(x => x.ProductName).HasMaxLength(256).IsRequired();
            b.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            b.Property(x => x.Quantity).IsRequired();

            b.HasIndex(x => new { x.CartId, x.ProductId }).IsUnique(); // un produs o singură linie per coș
        }
    }
}
