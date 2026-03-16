using EnterprisePOS.API.Domain.Entities.POSDevice;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterprisePOS.API.Infrastructure.Persistence.Configurations
{
    public class POSDeviceConfiguration : IEntityTypeConfiguration<POSDevice>
    {
        public void Configure(EntityTypeBuilder<POSDevice> builder)
        {
            builder.ToTable("POSDevices");

            builder.Property(x => x.Name)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.DeviceCode)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.DeviceType)
                .HasMaxLength(50);

            builder.HasIndex(x => new { x.TenantId, x.BranchId, x.DeviceCode })
                .IsUnique();

            builder.HasOne(x => x.Tenant)
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Branch)
                .WithMany()
                .HasForeignKey(x => x.BranchId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}