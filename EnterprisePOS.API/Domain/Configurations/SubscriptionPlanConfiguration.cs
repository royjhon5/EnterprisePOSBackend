using EnterprisePOS.API.Domain.Entities.Subscription;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterprisePOS.API.Infrastructure.Persistence.Configurations
{
    public class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
    {
        public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
        {
            builder.ToTable("SubscriptionPlans");

            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Code).HasMaxLength(50).IsRequired();

            builder.Property(x => x.MonthlyPrice).HasColumnType("decimal(18,2)");
            builder.Property(x => x.YearlyPrice).HasColumnType("decimal(18,2)");
            builder.Property(x => x.LifetimePrice).HasColumnType("decimal(18,2)");

            builder.HasIndex(x => x.Code).IsUnique();
        }
    }
}