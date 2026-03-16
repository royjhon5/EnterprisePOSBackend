using EnterprisePOS.API.Domain.Entities.Sync;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterprisePOS.API.Infrastructure.Persistence.Configurations
{
    public class SyncQueueConfiguration : IEntityTypeConfiguration<SyncQueue>
    {
        public void Configure(EntityTypeBuilder<SyncQueue> builder)
        {
            builder.ToTable("SyncQueues");

            builder.Property(x => x.EntityName)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.EntityId)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.ActionType)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.PayloadJson)
                .HasColumnType("longtext")
                .IsRequired();

            builder.Property(x => x.SyncStatus)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.ErrorMessage)
                .HasMaxLength(2000);

            builder.HasIndex(x => new { x.TenantId, x.BranchId, x.SyncStatus });

            builder.HasOne(x => x.Tenant)
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Branch)
                .WithMany()
                .HasForeignKey(x => x.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.POSDevice)
                .WithMany()
                .HasForeignKey(x => x.POSDeviceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}