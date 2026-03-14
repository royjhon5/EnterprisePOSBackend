using BookingPoint.API.Models.DTO.Inventory;
using MediatR;

namespace BookingPoint.API.Application.Commands.Inventory
{
    public record CreateInventoryItemCommand(CreateInvtentoryItemDTO Inventory): IRequest<CommandResult<long>>
    {
    }
}
