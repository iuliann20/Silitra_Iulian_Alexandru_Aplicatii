using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Persistence.Constants;

namespace PaymentService.Persistence.Configurations
{
    internal sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> b)
        {
            b.ToTable(TableNames.Payments);
            b.HasKey(x => x.Id);

            b.HasIndex(x => x.OrderId).IsUnique();

            b.Property(x => x.Reference).IsRequired().HasMaxLength(50);
            b.Property(x => x.Amount).HasColumnType("decimal(18,2)").IsRequired();
            b.Property(x => x.Currency).IsRequired().HasMaxLength(10);
            b.Property(x => x.Status).IsRequired().HasConversion<int>();
            b.Property(x => x.CreatedAtUtc).IsRequired();
            b.Property(x => x.UpdatedAtUtc).IsRequired();
            b.Property(x => x.ProviderPaymentId).HasMaxLength(100);
            b.Property(x => x.FailureReason).HasMaxLength(300);
        }
    }

}
