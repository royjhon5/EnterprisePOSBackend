using EnterprisePOS.API.Models.DTO.Room;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room
{
    public record UpdateRoomCommand(long Id, CreateRoomDTO Room) : IRequest<CommandResult<bool>>
    {
    }
}
