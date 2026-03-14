using EnterprisePOS.API.Models.DTO.Room;
using MediatR;

namespace EnterprisePOS.API.Application.Queries.Room
{
    public record GetRoomsBySearchQuery(DateTimeOffset StartDate, DateTimeOffset EndDate, int Take) : IRequest<QueryResult<List<CreateRoomResultDTO>>>
    {
    }
}
