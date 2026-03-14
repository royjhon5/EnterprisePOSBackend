using EnterprisePOS.API.Models.DTO.Room;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.Housekeeping
{
    public record CreateHousekeepingTaskCommand(CreateHousekeepingTaskDTO Housekeeping): IRequest<CommandResult<long>>
    {
    }
}
