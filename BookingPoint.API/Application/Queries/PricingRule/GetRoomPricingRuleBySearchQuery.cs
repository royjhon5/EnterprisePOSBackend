using BookingPoint.API.Models;
using BookingPoint.API.Models.DTO.PricingRule;
using BookingPoint.API.Models.DTO.Room;
using MediatR;

namespace BookingPoint.API.Application.Queries.PricingRule
{
    public record GetRoomPricingRuleBySearchQuery(string SearchKey, ExtendedParameters ExtendedParameters) : IRequest<QueryPageResult<List<CreatePricingRuleResultDTO>>>
    {
    }
}
