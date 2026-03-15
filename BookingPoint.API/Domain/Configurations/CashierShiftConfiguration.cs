using EnterprisePOS.API.Domain.Entities.POSDevice;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterprisePOS.API.Infrastructure.Persistence.Configurations
{
    public class CashierShiftConfiguration : IEntityTypeConfiguration<CashierShift>
    {
        public void Configure(EntityTypeBuilder<CashierShift> builder)
        {
            builder.ToTable("CashierShifts");

            builder.Property(x => x.OpeningCash).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ClosingCash).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Status).HasMaxLength(50).IsRequired();

            builder.HasIndex(x => new { x.TenantId, x.BranchId, x.UserId, x.OpenedAt });

            builder.HasOne(x => x.Tenant)
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Branch)
                .WithMany()
                .HasForeignKey(x => x.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.CashRegister)
                .WithMany()
                .HasForeignKey(x => x.CashRegisterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}