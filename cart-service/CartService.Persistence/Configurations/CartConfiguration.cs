using CartService.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using CartService.Persistence.Constants;

namespace CartService.Persistence.Configurations
{
    internal sealed class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> b)
        {
            b.ToTable(TableNames.Carts);
            b.HasKey(x => x.Id);

            b.Property(x => x.Id).ValueGeneratedNever();

            b.HasIndex(x => x.UserId).IsUnique();

            b.Property(x => x.UpdatedAtUtc)
             .IsRequired()
             .ValueGeneratedNever();

            b.Property(x => x.GuestKey).HasMaxLength(100);
            b.HasIndex(x => x.GuestKey).IsUnique().HasFilter("[GuestKey] IS NOT NULL");

            b.Property(x => x.RowVersion).IsRowVersion();

            b.HasMany<CartItem>(c => c.Items)
                .WithOne()
                .HasForeignKey(x => x.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            var nav = b.Metadata.FindNavigation(nameof(Cart.Items))!;
            nav.SetField("_items");
            nav.SetPropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}

