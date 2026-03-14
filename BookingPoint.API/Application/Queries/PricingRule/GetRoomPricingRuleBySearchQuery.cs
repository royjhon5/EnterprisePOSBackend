using EnterprisePOS.API.Models;
using EnterprisePOS.API.Models.DTO.PricingRule;
using EnterprisePOS.API.Models.DTO.Room;
using MediatR;

namespace EnterprisePOS.API.Application.Queries.PricingRule
{
    public record GetRoomPricingRuleBySearchQuery(string SearchKey, ExtendedParameters ExtendedParameters) : IRequest<QueryPageResult<List<CreatePricingRuleResultDTO>>>
    {
    }
}
