using BookingPoint.API.Models;
using BookingPoint.API.Models.DTO.Inventory;
using MediatR;

namespace BookingPoint.API.Application.Queries.Inventory
{
    public record GetInventoryItemBySearchKeyQuery(string SearchKey, ExtendedParameters ExtendedParameters): IRequest<QueryPageResult<List<CreateInvtentoryItemResultDTO>>>
    {
    }
}
