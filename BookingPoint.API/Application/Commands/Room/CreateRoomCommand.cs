using BookingPoint.API.Models.DTO.Room;
using MediatR;

namespace BookingPoint.API.Application.Commands.Room
{
    public record CreateRoomCommand(CreateRoomDTO Room): IRequest<CommandResult<long>>
    {
    }
}
