using EnterprisePOS.API.Domain.Entities.Customer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterprisePOS.API.Infrastructure.Persistence.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customer");

            builder.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.LastName).HasMaxLength(100);
            builder.Property(x => x.Email).HasMaxLength(150);
            builder.Property(x => x.MobileNumber).HasMaxLength(50);
            builder.Property(x => x.Address).HasMaxLength(500);

            builder.HasIndex(x => new { x.TenantId, x.Email });
            builder.HasIndex(x => new { x.TenantId, x.MobileNumber });
        }
    }
}