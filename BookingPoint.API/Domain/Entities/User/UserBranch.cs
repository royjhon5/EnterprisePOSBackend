using EnterprisePOS.API.Domain.Entities.Base;

namespace EnterprisePOS.API.Domain.Entities.User
{
    public class UserBranch : BaseEntity
    {
        public string UserId { get; set; } = default!;
        public virtual ApplicationUser User { get; set; } = default!;

        public long BranchId { get; set; }
        public virtual Branch.Branch Branch { get; set; } = default!;

        public bool IsDefault { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
