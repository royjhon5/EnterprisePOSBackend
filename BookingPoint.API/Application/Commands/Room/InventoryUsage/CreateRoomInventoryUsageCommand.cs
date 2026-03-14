using EnterprisePOS.API.Models.DTO.Inventory;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.InventoryUsage
{
    public record CreateRoomInventoryUsageCommand(long RoomInventoryId, CreateInventoryUsageDTO InventoryUsage) : IRequest<CommandResult<long>>
    {
    }
}
