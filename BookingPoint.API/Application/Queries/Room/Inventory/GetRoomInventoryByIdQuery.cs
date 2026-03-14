using EnterprisePOS.API.Models.DTO.Room;
using MediatR;

namespace EnterprisePOS.API.Application.Queries.Room.Inventory
{
    public record GetRoomInventoryByIdQuery(long RoomId): IRequest<QueryResult<List<CreateRoomInventoryResultDTO>>>
    {
    }
}
