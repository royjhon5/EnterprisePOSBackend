using BookingPoint.API.Models.DTO.Inventory;
using MediatR;

namespace BookingPoint.API.Application.Commands.Room.InventoryUsage
{
    public record CreateRoomInventoryUsageCommand(long RoomInventoryId, CreateInventoryUsageDTO InventoryUsage) : IRequest<CommandResult<long>>
    {
    }
}
