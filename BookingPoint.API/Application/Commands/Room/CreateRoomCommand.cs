using EnterprisePOS.API.Models.DTO.Room;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room
{
    public record CreateRoomCommand(CreateRoomDTO Room): IRequest<CommandResult<long>>
    {
    }
}
