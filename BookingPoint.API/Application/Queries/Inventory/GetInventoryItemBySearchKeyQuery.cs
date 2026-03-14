using EnterprisePOS.API.Models;
using EnterprisePOS.API.Models.DTO.Inventory;
using MediatR;

namespace EnterprisePOS.API.Application.Queries.Inventory
{
    public record GetInventoryItemBySearchKeyQuery(string SearchKey, ExtendedParameters ExtendedParameters): IRequest<QueryPageResult<List<CreateInvtentoryItemResultDTO>>>
    {
    }
}
