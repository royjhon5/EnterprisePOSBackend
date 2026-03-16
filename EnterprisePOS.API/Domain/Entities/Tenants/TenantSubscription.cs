using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Subscription;

namespace EnterprisePOS.API.Domain.Entities.Tenants
{
    public class TenantSubscription : BaseEntity
    {
        public long TenantId { get; set; }
        public virtual Tenant Tenant { get; set; } = default!;

        public long SubscriptionPlanId { get; set; }
        public virtual SubscriptionPlan SubscriptionPlan { get; set; } = default!;

        public string BillingCycle { get; set; } = default!; // Monthly, Yearly, Lifetime
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
        public bool AutoRenew { get; set; }
        public bool IsTrial { get; set; }
        public bool IsLifetime { get; set; }
        public bool IsActive { get; set; } = true;
        public decimal AmountPaid { get; set; }
        public string Status { get; set; } = default!; // Active, Expired, Suspended, Cancelled
    }
}
