using BookingPoint.API.Models.DTO.Inventory;
using MediatR;

namespace BookingPoint.API.Application.Queries.Inventory.Usage
{
    public record GetInventoryUsageByInventoryItemIdQuery(long InventoryItemId): IRequest<QueryResult<List<CreateInventoryUsageResultDTO>>>
    {
    }
}
