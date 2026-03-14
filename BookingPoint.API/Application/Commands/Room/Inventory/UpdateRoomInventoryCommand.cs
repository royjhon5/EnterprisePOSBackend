using BookingPoint.API.Models.DTO.Room;
using MediatR;

namespace BookingPoint.API.Application.Commands.Room.Inventory
{
    public record UpdateRoomInventoryCommand(long Id, CreateRoomInventoryDTO RoomInventory): IRequest<CommandResult<bool>>
    {
    }
}
