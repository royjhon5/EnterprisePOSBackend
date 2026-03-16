using EnterprisePOS.API.Domain.Entities.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterprisePOS.API.Infrastructure.Persistence.Configurations
{
    public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.ToTable("Permissions");

            builder.Property(x => x.Code).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Group).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(300);

            builder.HasIndex(x => x.Code).IsUnique();
        }
    }
}