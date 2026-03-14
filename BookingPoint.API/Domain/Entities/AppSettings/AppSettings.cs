using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Tenants;

namespace EnterprisePOS.API.Domain.Entities.AppSettings
{
    public class AppSettings : BaseEntity
    {
        public long TenantId { set; get; }
        public virtual Tenant Tenant { set; get; }
        public string? HEADERCOLOR { set; get; }
        public string? HEADERERLOGO { set; get; }
        public string? PRIMARYCOLOR { set; get; }
        public string? SECONDARYCOLOR { set; get; }
        public string? TERTIARYCOLOR { set; get; }
        public string? FOOTERCOLOR { set; get; }
        public string? FOOTERLOGO { set; get; }
        public string? FAVICON { set; get; }
        public string? WEBSITETITLE { set; get; }
        public string? TERMSANDCONDITION { set; get; }
        public string? PRIVACYPOLICY { set; get; }
        public string? CONTACTNUMBER { set; get; }
        public string? EMAILADDRESS { set; get; }
    }
}
