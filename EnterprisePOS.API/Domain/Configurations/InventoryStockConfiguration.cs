using EnterprisePOS.API.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterprisePOS.API.Infrastructure.Persistence.Configurations
{
    public class InventoryStockConfiguration : IEntityTypeConfiguration<InventoryStock>
    {
        public void Configure(EntityTypeBuilder<InventoryStock> builder)
        {
            builder.ToTable("InventoryStocks");

            builder.Property(x => x.QuantityOnHand)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.ReservedQuantity)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.ReorderLevel)
                .HasColumnType("decimal(18,2)");

            builder.HasIndex(x => new { x.TenantId, x.BranchId, x.ProductId })
                .IsUnique();

            builder.HasOne(x => x.Tenant)
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Branch)
                .WithMany()
                .HasForeignKey(x => x.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}