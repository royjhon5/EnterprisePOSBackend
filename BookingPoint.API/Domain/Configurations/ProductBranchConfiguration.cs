using EnterprisePOS.API.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterprisePOS.API.Infrastructure.Persistence.Configurations
{
    public class ProductBranchConfiguration : IEntityTypeConfiguration<ProductBranch>
    {
        public void Configure(EntityTypeBuilder<ProductBranch> builder)
        {
            builder.ToTable("ProductBranches");

            builder.Property(x => x.CostPrice).HasColumnType("decimal(18,2)");
            builder.Property(x => x.SellingPrice).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ReorderLevel).HasColumnType("decimal(18,2)");

            builder.HasIndex(x => new { x.ProductId, x.BranchId }).IsUnique();

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Branch)
                .WithMany()
                .HasForeignKey(x => x.BranchId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}