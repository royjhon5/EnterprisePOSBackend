using BookingPoint.API.Domain.DatabaseContext;
using BookingPoint.API.Domain.Entities.PricingRules;
using BookingPoint.API.Domain.Entities.User;
using BookingPoint.API.Helpers;
using BookingPoint.API.Models.DTO.PricingRule;
using BookingPoint.API.Services;
using MediatR;

namespace BookingPoint.API.Application.Queries.PricingRule
{
    public class GetRoomPricingRuleBySearchQueryHandler : IRequestHandler<GetRoomPricingRuleBySearchQuery, QueryPageResult<List<CreatePricingRuleResultDTO>>>, IMediatorHandler
    {
        private readonly BookingPointDbContext _context;

        public GetRoomPricingRuleBySearchQueryHandler(BookingPointDbContext context)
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
