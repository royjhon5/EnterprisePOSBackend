using EnterprisePOS.API.Models.DTO.Room;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.Inventory
{
    public record CreateRoomInventoryCommand(CreateRoomInventoryDTO RoomInventory): IRequest<CommandResult<long>>
    {
    }
}
