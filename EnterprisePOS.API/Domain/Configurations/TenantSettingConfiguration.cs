using EnterprisePOS.API.Domain.Entities.Tenants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterprisePOS.API.Infrastructure.Persistence.Configurations
{
    public class TenantSettingConfiguration : IEntityTypeConfiguration<TenantSetting>
    {
        public void Configure(EntityTypeBuilder<TenantSetting> builder)
        {
            builder.ToTable("TenantSettings");

            builder.Property(x => x.Key).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Value).HasMaxLength(2000).IsRequired();
            builder.Property(x => x.Misc).HasMaxLength(2000);

            builder.HasIndex(x => new { x.TenantId, x.Key }).IsUnique();
        }
    }
}