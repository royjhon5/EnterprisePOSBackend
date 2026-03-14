using MediatR;

namespace BookingPoint.API.Application.Commands.PricingRule
{
    public record DeleteRoomPricingRuleCommand(long Id): IRequest<CommandResult<bool>>
    {
    }
}
