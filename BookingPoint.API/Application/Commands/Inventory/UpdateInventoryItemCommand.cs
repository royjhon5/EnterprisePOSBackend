using BookingPoint.API.Models.DTO.Inventory;
using MediatR;

namespace BookingPoint.API.Application.Commands.Inventory
{
    public record UpdateInventoryItemCommand(long Id, UpdateInventoryItemDTO Inventory): IRequest<CommandResult<bool>>
    {
    }
}
