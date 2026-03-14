using EnterprisePOS.API.Models.DTO.PricingRule;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.PricingRule
{
    public record CreateRoomPricingRuleCommand(CreatePricingRuleDTO PricingRule): IRequest<CommandResult<long>>
    {
    }
}
