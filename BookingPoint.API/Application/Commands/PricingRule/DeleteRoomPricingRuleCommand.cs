using MediatR;

namespace EnterprisePOS.API.Application.Commands.PricingRule
{
    public record DeleteRoomPricingRuleCommand(long Id): IRequest<CommandResult<bool>>
    {
    }
}
