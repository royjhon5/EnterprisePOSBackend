using MediatR;

namespace BookingPoint.API.Application.Commands.Room.Comment
{
    public record DeleteRoomCommentCommand(int Id): IRequest<CommandResult<bool>>
    {
    }
}
