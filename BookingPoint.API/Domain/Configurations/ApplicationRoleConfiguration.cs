using EnterprisePOS.API.Domain.Entities.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterprisePOS.API.Infrastructure.Persistence.Configurations
{
    public class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            // DO NOT put ToTable here

            builder.Property(x => x.Description)
                .HasMaxLength(300);

            builder.HasIndex(x => new { x.TenantId, x.NormalizedName })
                .IsUnique();
        }
    }
}