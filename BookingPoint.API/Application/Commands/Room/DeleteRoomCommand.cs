using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room
{
    public record DeleteRoomCommand(long Id): IRequest<CommandResult<bool>>
    {
    }
}
