using MediatR;

namespace BookingPoint.API.Application.Commands.Room.Comment
{
    public record CreateRoomCommentCommand(int RoomId, string Name): IRequest<CommandResult<long>>
    {
    }
}
