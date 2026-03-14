using BookingPoint.API.Models.DTO.Room;
using MediatR;

namespace BookingPoint.API.Application.Queries.Room.Inventory
{
    public record GetRoomInventoryByIdQuery(long RoomId): IRequest<QueryResult<List<CreateRoomInventoryResultDTO>>>
    {
    }
}
