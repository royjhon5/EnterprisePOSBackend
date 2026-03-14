using BookingPoint.API.Models.DTO.Room;
using MediatR;

namespace BookingPoint.API.Application.Commands.Room
{
    public record UpdateRoomCommand(long Id, CreateRoomDTO Room) : IRequest<CommandResult<bool>>
    {
    }
}
