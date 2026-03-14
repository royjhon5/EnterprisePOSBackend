using BookingPoint.API.Domain.DatabaseContext;
using BookingPoint.API.Models.DTO.Inventory;
using BookingPoint.API.Services;
using BookingPoint.API.Services.Validations.Props;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BookingPoint.API.Application.Queries.Inventory.Usage
{
    public class GetInventoryUsageByInventoryItemIdQueryHandler : IRequestHandler<GetInventoryUsageByInventoryItemIdQuery, QueryResult<List<CreateInventoryUsageResultDTO>>>, IMediatorHandler
    {
        private readonly BookingPointDbContext _context;

        public GetInventoryUsageByInventoryItemIdQueryHandler(BookingPointDbContext context)
        {
            _context = context;
        }

        public async Task<QueryResult<List<CreateInventoryUsageResultDTO>>> Handle(GetInventoryUsageByInventoryItemIdQuery request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.InventoryItemId, nameof(request.InventoryItemId), true).Min(1).Max(10);

            if (validator.ContainsError())
            {
                return new QueryResult<List<CreateInventoryUsageResultDTO>>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.InventoryUsages
                .Include(c =>c.Room)
                .Include(c => c.InventoryItem)
                .Where(c => c.InventoryItemId == request.InventoryItemId)
                .ToListAsync();

            return new QueryResult<List<CreateInventoryUsageResultDTO>>
            {
                Response = result.Select(c => new CreateInventoryUsageResultDTO
                {
                    HousekeepingTaskId = c.HousekeepingTaskId,
                    InventoryItemId = c.InventoryItemId,
                    Id = c.Id,
                    Notes = c.Notes,
                    QuantityUsed = c.QuantityUsed,
                    RoomId = c.RoomId,
                    RoomName = c.Room?.Name!,
                    InventoryName = c.InventoryItem.Name,
                    UsedDate = c.UsedDate
                }).ToList()
            };
        }
    }
}
