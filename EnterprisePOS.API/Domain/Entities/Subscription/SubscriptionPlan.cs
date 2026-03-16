using EnterprisePOS.API.Domain.Entities.Base;

namespace EnterprisePOS.API.Domain.Entities.Subscription
{
    public class SubscriptionPlan : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;

        public decimal MonthlyPrice { get; set; }
        public decimal YearlyPrice { get; set; }
        public decimal LifetimePrice { get; set; }

        public int MaxBranches { get; set; }
        public int MaxUsers { get; set; }
        public int MaxProducts { get; set; }
        public int MaxDevices { get; set; }

        public bool HasOfflineMode { get; set; }
        public bool HasMultiBranch { get; set; }
        public bool HasAdvancedReports { get; set; }
        public bool HasRestaurantModule { get; set; }
        public bool HasRetailModule { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
