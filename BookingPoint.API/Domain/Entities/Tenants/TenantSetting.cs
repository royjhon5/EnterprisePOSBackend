using EnterprisePOS.API.Domain.Entities.Base;

namespace EnterprisePOS.API.Domain.Entities.Tenants
{
    public class TenantSetting : BaseEntity
    {
        public long TenantId { get; set; }
        public virtual Tenant Tenant { get; set; } = default!;
        public string Key { get; set; }
        public string Value { set; get; }
        public string? Misc { set; get; }
    }
}
