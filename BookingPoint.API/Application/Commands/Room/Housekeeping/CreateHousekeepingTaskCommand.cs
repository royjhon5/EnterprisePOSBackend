using BookingPoint.API.Models.DTO.Room;
using MediatR;

namespace BookingPoint.API.Application.Commands.Room.Housekeeping
{
    public record CreateHousekeepingTaskCommand(CreateHousekeepingTaskDTO Housekeeping): IRequest<CommandResult<long>>
    {
    }
}
