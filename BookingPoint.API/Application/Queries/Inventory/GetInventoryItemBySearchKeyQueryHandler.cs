using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Domain.Entities.Inventories;
using EnterprisePOS.API.Domain.Entities.PricingRules;
using EnterprisePOS.API.Helpers;
using EnterprisePOS.API.Models.DTO.Inventory;
using EnterprisePOS.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnterprisePOS.API.Application.Queries.Inventory
{
    public class GetInventoryItemBySearchKeyQueryHandler: IRequestHandler<GetInventoryItemBySearchKeyQuery, QueryPageResult<List<CreateInvtentoryItemResultDTO>>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public GetInventoryItemBySearchKeyQueryHandler(EnterprisePOSDbContext context)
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
