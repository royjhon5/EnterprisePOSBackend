using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Domain.Entities.PricingRules;
using EnterprisePOS.API.Domain.Entities.User;
using EnterprisePOS.API.Helpers;
using EnterprisePOS.API.Models.DTO.PricingRule;
using EnterprisePOS.API.Services;
using MediatR;

namespace EnterprisePOS.API.Application.Queries.PricingRule
{
    public class GetRoomPricingRuleBySearchQueryHandler : IRequestHandler<GetRoomPricingRuleBySearchQuery, QueryPageResult<List<CreatePricingRuleResultDTO>>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public GetRoomPricingRuleBySearchQueryHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<QueryPageResult<List<CreatePricingRuleResultDTO>>> Handle(GetRoomPricingRuleBySearchQuery request, CancellationToken cancellationToken)
        {
            var rules = _context.RoomPricingRules
                .Where(c =>
                    (string.IsNullOrEmpty(request.SearchKey) || c.RuleName.Contains(request.SearchKey)) &&
                    c.IsActive)
                .OrderByDescending(c => c.DateCreated);

            var dataResult = await PageResult<RoomPricingRule>.ToPagedListAsync(rules, request.ExtendedParameters.PageNumber,
            request.ExtendedParameters.PageSize);

            return new QueryPageResult<List<CreatePricingRuleResultDTO>>
            {
                PageDetails = dataResult.ExtendedPageDetails,
                Response = dataResult.DataResult.Select(c => new CreatePricingRuleResultDTO
                {
                    Id = c.Id,
                    IsActive = c.IsActive,
                    Description = c.Description,
                    DiscountPercentage = c.DiscountPercentage,
                    FixedPrice = c.FixedPrice,
                    EndDate = c.EndDate,
                    IsHolidayPromo = c.IsHolidayPromo,
                    PriceMultiplier = c.PriceMultiplier,
                    RoomId = c.RoomId,
                    RuleName = c.RuleName,
                    StartDate = c.StartDate,
                    DateCreated = c.DateCreated,
                    TenantId = c.TenantId,
                }).ToList()
            };
        }
    }
}
