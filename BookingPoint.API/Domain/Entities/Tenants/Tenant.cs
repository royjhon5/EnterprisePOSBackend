using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace EnterprisePOS.API.Domain.Entities.Tenants
{
    public class Tenant : BaseEntity
    {
        public string Name { set; get; }
        public string Description { set; get; }
        public string Address { set; get; }
        public string ContactNumber { set; get; }
        public string Domain { set; get; }
        public string City { set; get; }
        public string Region { set; get; }
        public string Code { set; get; }
        public string Email { set; get; }
        public ICollection<TenantSetting>? TenantSettings { set; get; }
        public ICollection<ApplicationUser>? ApplicationUsers { set; get; }
    }
}
