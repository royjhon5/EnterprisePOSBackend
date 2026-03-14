using EnterprisePOS.API.Models.DTO.PricingRule;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.PricingRule
{
    public record UpdateRoomPricingRuleCommand(long Id, CreatePricingRuleDTO PricingRule): IRequest<CommandResult<bool>>
    {
    }
}
