using BookingPoint.API.Models.DTO.PricingRule;
using MediatR;

namespace BookingPoint.API.Application.Commands.PricingRule
{
    public record CreateRoomPricingRuleCommand(CreatePricingRuleDTO PricingRule): IRequest<CommandResult<long>>
    {
    }
}
