using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Rooms;
using EnterprisePOS.API.Domain.Entities.Tenants;

namespace EnterprisePOS.API.Domain.Entities.PricingRules
{
    public class RoomPricingRule : BaseEntity
    {
        public long TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }
        public long? RoomId { get; set; }
        public virtual Room? Room { get; set; }
        public string RuleName { get; set; }
        public string? Description { get; set; }
        public decimal? DiscountPercentage { get; set; } 
        public decimal? FixedPrice { get; set; } 
        public decimal? PriceMultiplier { get; set; } 
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsHolidayPromo { get; set; } = false;
    }
}
