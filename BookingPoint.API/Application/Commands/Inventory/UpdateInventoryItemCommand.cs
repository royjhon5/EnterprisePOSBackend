using EnterprisePOS.API.Models.DTO.Inventory;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Inventory
{
    public record UpdateInventoryItemCommand(long Id, UpdateInventoryItemDTO Inventory): IRequest<CommandResult<bool>>
    {
    }
}
