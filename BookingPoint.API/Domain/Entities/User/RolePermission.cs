using EnterprisePOS.API.Domain.Entities.Base;

namespace EnterprisePOS.API.Domain.Entities.User
{
    public class RolePermission : BaseEntity
    {
        public string RoleId { get; set; } = default!;
        public virtual ApplicationRole Role { get; set; } = default!;

        public long PermissionId { get; set; }
        public virtual Permission Permission { get; set; } = default!;
    }
}
