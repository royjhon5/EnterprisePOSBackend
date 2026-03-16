using EnterprisePOS.API.Domain.Entities.AuditLog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterprisePOS.API.Infrastructure.Persistence.Configurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs");

            builder.Property(x => x.EntityName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.EntityId).HasMaxLength(100).IsRequired();
            builder.Property(x => x.ActionType).HasMaxLength(50).IsRequired();
            builder.Property(x => x.OldValues).HasColumnType("longtext");
            builder.Property(x => x.NewValues).HasColumnType("longtext");
            builder.Property(x => x.IpAddress).HasMaxLength(100);
            builder.Property(x => x.DeviceName).HasMaxLength(200);
            builder.Property(x => x.Remarks).HasMaxLength(500);

            builder.HasIndex(x => new { x.TenantId, x.EntityName, x.EntityId });
        }
    }
}