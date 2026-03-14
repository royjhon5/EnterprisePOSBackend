using EnterprisePOS.API.Models.DTO.Inventory;
using MediatR;

namespace EnterprisePOS.API.Application.Queries.Inventory.Usage
{
    public record GetInventoryUsageByInventoryItemIdQuery(long InventoryItemId): IRequest<QueryResult<List<CreateInventoryUsageResultDTO>>>
    {
    }
}
