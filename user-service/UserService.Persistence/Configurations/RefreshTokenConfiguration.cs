using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using UserService.Domain.Entities;
using UserService.Persistence.Constants;

namespace UserService.Persistence.Configurations
{
    internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable(TableNames.RefreshToken);
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Token).IsRequired().HasMaxLength(200);
            builder.Property(x => x.ExpiresAtUtc).IsRequired();
            builder.Property(x => x.CreatedAtUtc).IsRequired();
        }
    }
}
