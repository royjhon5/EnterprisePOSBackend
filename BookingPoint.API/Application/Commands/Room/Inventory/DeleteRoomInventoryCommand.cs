using MediatR;

namespace BookingPoint.API.Application.Commands.Room.Inventory
{
    public record DeleteRoomInventoryCommand(long Id): IRequest<CommandResult<bool>>
    {
    }
}
