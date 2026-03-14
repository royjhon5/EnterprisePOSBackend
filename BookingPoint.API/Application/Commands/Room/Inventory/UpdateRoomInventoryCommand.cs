using EnterprisePOS.API.Models.DTO.Room;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.Inventory
{
    public record UpdateRoomInventoryCommand(long Id, CreateRoomInventoryDTO RoomInventory): IRequest<CommandResult<bool>>
    {
    }
}
