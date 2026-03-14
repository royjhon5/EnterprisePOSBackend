using BookingPoint.API.Models.DTO.Room;
using MediatR;

namespace BookingPoint.API.Application.Queries.Room
{
    public record GetRoomsBySearchQuery(DateTimeOffset StartDate, DateTimeOffset EndDate, int Take) : IRequest<QueryResult<List<CreateRoomResultDTO>>>
    {
    }
}
