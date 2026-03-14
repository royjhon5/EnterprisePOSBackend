using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.Inventory
{
    public record DeleteRoomInventoryCommand(long Id): IRequest<CommandResult<bool>>
    {
    }
}
