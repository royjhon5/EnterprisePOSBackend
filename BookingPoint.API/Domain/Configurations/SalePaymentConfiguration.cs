using EnterprisePOS.API.Domain.Entities.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterprisePOS.API.Infrastructure.Persistence.Configurations
{
    public class SalePaymentConfiguration : IEntityTypeConfiguration<SalePayment>
    {
        public void Configure(EntityTypeBuilder<SalePayment> builder)
        {
            builder.ToTable("SalePayments");

            builder.Property(x => x.PaymentMethod).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ReferenceNo).HasMaxLength(100);
            builder.Property(x => x.Remarks).HasMaxLength(500);
        }
    }
}