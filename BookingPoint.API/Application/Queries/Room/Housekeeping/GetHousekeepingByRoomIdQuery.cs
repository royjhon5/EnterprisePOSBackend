using EnterprisePOS.API.Models.DTO.Room;
using MediatR;

namespace EnterprisePOS.API.Application.Queries.Room.Housekeeping
{
    public record GetHousekeepingByRoomIdQuery(long RoomId, int Take = 75): IRequest<QueryResult<List<CreateHousekeepingTasksResultDTO>>>
    {
    }
}
