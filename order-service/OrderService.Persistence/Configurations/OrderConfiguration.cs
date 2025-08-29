using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;
using OrderService.Persistence.Constants;

namespace OrderService.Persistence.Configurations
{
    internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> b)
        {
            b.ToTable(TableNames.Orders);
            b.HasKey(x => x.Id);

            b.Property(x => x.OrderNumber).IsRequired().HasMaxLength(40);
            b.Property(x => x.Status).IsRequired().HasConversion<int>();
            b.Property(x => x.CreatedAtUtc).IsRequired();
            b.Property(x => x.UpdatedAtUtc).IsRequired();
            b.Property(x => x.PaymentId).HasMaxLength(100);

            b.OwnsOne(x => x.ShippingAddress, addr =>
            {
                addr.Property(a => a.FullName).IsRequired().HasMaxLength(150);
                addr.Property(a => a.Phone).IsRequired().HasMaxLength(40);
                addr.Property(a => a.Line1).IsRequired().HasMaxLength(200);
                addr.Property(a => a.Line2).HasMaxLength(200);
                addr.Property(a => a.City).IsRequired().HasMaxLength(100);
                addr.Property(a => a.Region).IsRequired().HasMaxLength(100);
                addr.Property(a => a.PostalCode).IsRequired().HasMaxLength(20);
                addr.Property(a => a.Country).IsRequired().HasMaxLength(100);
            });

            b.Navigation(x => x.ShippingAddress).IsRequired();

            b.HasMany(x => x.Items).WithOne().HasForeignKey(i => i.OrderId)
             .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
