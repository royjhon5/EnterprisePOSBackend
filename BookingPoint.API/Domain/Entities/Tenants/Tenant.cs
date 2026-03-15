using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace EnterprisePOS.API.Domain.Entities.Tenants
{
    public class Tenant : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string ContactNumber { get; set; } = default!;
        public string Domain { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Region { get; set; } = default!;
        public string Code { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? IndustryType { get; set; }
        public string? DefaultCurrency { get; set; }
        public string? DefaultTimezone { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual ICollection<TenantSetting>? TenantSettings { get; set; }
        public virtual ICollection<ApplicationUser>? ApplicationUsers { get; set; }
        public virtual ICollection<Branch.Branch>? Branches { get; set; }
        public virtual ICollection<TenantSubscription>? TenantSubscriptions { get; set; }
    }
}
