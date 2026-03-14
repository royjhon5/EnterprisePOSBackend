using MediatR;

namespace BookingPoint.API.Application.Commands.Room
{
    public record DeleteRoomCommand(long Id): IRequest<CommandResult<bool>>
    {
    }
}
