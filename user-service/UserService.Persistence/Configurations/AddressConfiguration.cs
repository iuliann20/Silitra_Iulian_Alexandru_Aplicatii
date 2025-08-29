using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using UserService.Domain.Entities;
using UserService.Persistence.Constants;

namespace UserService.Persistence.Configurations
{
    internal sealed class AddressConfiguration : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.ToTable(TableNames.Addresses);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Street).IsRequired();
            builder.Property(x => x.City).IsRequired();
            builder.Property(x => x.ZipCode).IsRequired();
            builder.Property(x => x.Country).IsRequired();
        }
    }
}
