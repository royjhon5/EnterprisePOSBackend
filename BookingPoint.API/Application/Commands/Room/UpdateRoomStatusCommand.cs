using MediatR;

namespace BookingPoint.API.Application.Commands.Room
{
    public record UpdateRoomStatusCommand(long Id, string Status): IRequest<CommandResult<bool>>
    {
    }
}
