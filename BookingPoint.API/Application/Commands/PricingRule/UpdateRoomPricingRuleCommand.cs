using BookingPoint.API.Models.DTO.PricingRule;
using MediatR;

namespace BookingPoint.API.Application.Commands.PricingRule
{
    public record UpdateRoomPricingRuleCommand(long Id, CreatePricingRuleDTO PricingRule): IRequest<CommandResult<bool>>
    {
    }
}
