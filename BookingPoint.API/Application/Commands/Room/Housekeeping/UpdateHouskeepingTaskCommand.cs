using BookingPoint.API.Models.DTO.Room;
using MediatR;

namespace BookingPoint.API.Application.Commands.Room.Housekeeping
{
    public record UpdateHouskeepingTaskCommand(long Id, CreateHousekeepingTaskDTO Housekeeping): IRequest<CommandResult<bool>>
    {
    }
}
