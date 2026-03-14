using EnterprisePOS.API.Models.DTO.Room;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.Housekeeping
{
    public record UpdateHouskeepingTaskCommand(long Id, CreateHousekeepingTaskDTO Housekeeping): IRequest<CommandResult<bool>>
    {
    }
}
