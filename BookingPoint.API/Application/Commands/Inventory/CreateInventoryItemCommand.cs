using EnterprisePOS.API.Models.DTO.Inventory;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Inventory
{
    public record CreateInventoryItemCommand(CreateInvtentoryItemDTO Inventory): IRequest<CommandResult<long>>
    {
    }
}
