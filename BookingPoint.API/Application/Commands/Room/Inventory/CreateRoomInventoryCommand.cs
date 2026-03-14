using BookingPoint.API.Models.DTO.Room;
using MediatR;

namespace BookingPoint.API.Application.Commands.Room.Inventory
{
    public record CreateRoomInventoryCommand(CreateRoomInventoryDTO RoomInventory): IRequest<CommandResult<long>>
    {
    }
}
