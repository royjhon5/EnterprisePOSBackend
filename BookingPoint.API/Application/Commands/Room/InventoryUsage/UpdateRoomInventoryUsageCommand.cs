using EnterprisePOS.API.Models.DTO.Inventory;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.InventoryUsage
{
    public record UpdateRoomInventoryUsageCommand(long Id, long RoomInventoryId, CreateInventoryUsageDTO InventoryUsage, string Operation): IRequest<CommandResult<bool>>
    {
    }
}
