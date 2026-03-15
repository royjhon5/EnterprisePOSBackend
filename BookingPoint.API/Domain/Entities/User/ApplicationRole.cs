using Microsoft.AspNetCore.Identity;

namespace EnterprisePOS.API.Domain.Entities.User
{
    public class ApplicationRole : IdentityRole
    {
        public long TenantId { get; set; }
        public string? Description { get; set; }
        public bool IsSystemRole { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
