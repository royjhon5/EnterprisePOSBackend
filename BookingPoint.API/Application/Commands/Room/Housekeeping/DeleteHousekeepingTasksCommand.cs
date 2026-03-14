using MediatR;

namespace BookingPoint.API.Application.Commands.Room.Housekeeping
{
    public record DeleteHousekeepingTasksCommand(long Id): IRequest<CommandResult<bool>>
    {
    }
}
