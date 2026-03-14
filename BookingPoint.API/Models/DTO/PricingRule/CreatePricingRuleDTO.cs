using EnterprisePOS.API.Domain.Entities.Tenants;

namespace EnterprisePOS.API.Models.DTO.PricingRule
{
    public class CreatePricingRuleDTO
    {
        public long TenantId { get; set; }
        public long? RoomId { get; set; }
        public string RuleName { get; set; }
        public string? Description { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public decimal? FixedPrice { get; set; }
        public decimal? PriceMultiplier { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsHolidayPromo { get; set; }
    }

    public class CreatePricingRuleResultDTO : CreatePricingRuleDTO
    {
        public long Id { set; get; }
        public DateTimeOffset DateCreated { get; set; }
    }
}
