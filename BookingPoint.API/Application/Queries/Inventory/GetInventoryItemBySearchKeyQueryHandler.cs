using BookingPoint.API.Domain.DatabaseContext;
using BookingPoint.API.Domain.Entities.Inventories;
using BookingPoint.API.Domain.Entities.PricingRules;
using BookingPoint.API.Helpers;
using BookingPoint.API.Models.DTO.Inventory;
using BookingPoint.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BookingPoint.API.Application.Queries.Inventory
{
    public class GetInventoryItemBySearchKeyQueryHandler: IRequestHandler<GetInventoryItemBySearchKeyQuery, QueryPageResult<List<CreateInvtentoryItemResultDTO>>>, IMediatorHandler
    {
        private readonly BookingPointDbContext _context;

        public GetInventoryItemBySearchKeyQueryHandler(BookingPointDbContext context)
        {
            _context = context;
        }

        public async Task<QueryPageResult<List<CreateInvtentoryItemResultDTO>>> Handle(GetInventoryItemBySearchKeyQuery request, CancellationToken cancellationToken)
        {
            var result = _context.InventoryItems.Include(c =>c.RoomInventories)
                 .Where(c =>
                     (string.IsNullOrEmpty(request.SearchKey) || c.Name.Contains(request.SearchKey)))
                 .OrderByDescending(c => c.DateCreated);

            var dataResult = await PageResult<InventoryItem>.ToPagedListAsync(result, request.ExtendedParameters.PageNumber,
                request.ExtendedParameters.PageSize);

            return new QueryPageResult<List<CreateInvtentoryItemResultDTO>>
            {
                PageDetails = dataResult.ExtendedPageDetails,
                Response = dataResult.DataResult.Select(c => new CreateInvtentoryItemResultDTO
                {
                    Id = c.Id,
                    Name = c.Name,
                    Category = c.Category,
                    Quantity = c.Quantity,
                    Unit = c.Unit,
                    ReorderLevel = c.ReorderLevel
                }).ToList()
            };
        }
    }
}
