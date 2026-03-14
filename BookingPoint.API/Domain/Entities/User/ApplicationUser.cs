using EnterprisePOS.API.Domain.Entities.Tenants;
using Microsoft.AspNetCore.Identity;

namespace EnterprisePOS.API.Domain.Entities.User
{
    public class ApplicationUser : IdentityUser
    {
        public long TenantId { set; get; }
        public virtual Tenant Tenant { set; get; }
        public string FirstName { set; get; }
        public string LastName { set; get; }
        public DateTimeOffset? DateOfBirth { set; get; }
        public string? PhotoUrl { get; set; }
        public string? Nationality { set; get; }
        public string? CivilStatus { set; get; }
        public string? Suffix { get; set; }
        public string? Gender { get; set; }
        public string? Religion { set; get; }
        public string? Occupation { set; get; }
        public string? MobileNumber { get; set; }
        public string? Address { get; set; }
        public bool? IsDisabled { get; set; }
        public DateTimeOffset DateCreated { set; get; }
        public string? CreatedById { get; set; }
        public string? CreatedBy { get; set; }
        public string? LastModifiedById { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTimeOffset? LastModifiedDate { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsApproved { set; get; }
        public string? RefreshToken { get; set; }
    }
}
