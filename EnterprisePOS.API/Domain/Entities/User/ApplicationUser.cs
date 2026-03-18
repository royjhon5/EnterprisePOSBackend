using EnterprisePOS.API.Domain.Entities.Tenants;
using Microsoft.AspNetCore.Identity;

namespace EnterprisePOS.API.Domain.Entities.User
{
    public class ApplicationUser : IdentityUser
    {
        public long TenantId { get; set; }
        public virtual Tenant Tenant { get; set; } = default!;

        public long? DefaultBranchId { get; set; }
        public virtual Branch.Branch? DefaultBranch { get; set; }

        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public DateTimeOffset? DateOfBirth { get; set; }
        public string? PhotoUrl { get; set; }
        public string? Nationality { get; set; }
        public string? CivilStatus { get; set; }
        public string? Suffix { get; set; }
        public string? Gender { get; set; }
        public string? Religion { get; set; }
        public string? Occupation { get; set; }
        public string? MobileNumber { get; set; }
        public string? Address { get; set; }

        public bool IsDisabled { get; set; }
        public bool IsApproved { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; } = true;
        public bool MustChangePassword { get; set; }

        public DateTimeOffset DateCreated { get; set; }
        public string? CreatedById { get; set; }
        public string? CreatedBy { get; set; }
        public string? LastModifiedById { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTimeOffset? LastModifiedDate { get; set; }

        public string? RefreshToken { get; set; }
        public DateTimeOffset? LastLoginDate { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
