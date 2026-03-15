using EnterprisePOS.API.Domain.Entities.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterprisePOS.API.Infrastructure.Persistence.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.LastName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.PhotoUrl).HasMaxLength(500);
            builder.Property(x => x.Nationality).HasMaxLength(100);
            builder.Property(x => x.CivilStatus).HasMaxLength(50);
            builder.Property(x => x.Suffix).HasMaxLength(50);
            builder.Property(x => x.Gender).HasMaxLength(50);
            builder.Property(x => x.Religion).HasMaxLength(100);
            builder.Property(x => x.Occupation).HasMaxLength(100);
            builder.Property(x => x.MobileNumber).HasMaxLength(50);
            builder.Property(x => x.Address).HasMaxLength(500);
            builder.Property(x => x.RefreshToken).HasMaxLength(1000);

            builder.HasOne(x => x.Tenant)
                .WithMany(x => x.ApplicationUsers)
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.DefaultBranch)
                .WithMany()
                .HasForeignKey(x => x.DefaultBranchId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.TenantId, x.Email });
            builder.HasIndex(x => new { x.TenantId, x.UserName });
        }
    }
}