using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Models.DTO.Room;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnterprisePOS.API.Application.Queries.Room.Inventory
{
    public class GetRoomInventoryByIdQueryHandler : IRequestHandler<GetRoomInventoryByIdQuery, QueryResult<List<CreateRoomInventoryResultDTO>>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public GetRoomInventoryByIdQueryHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<QueryResult<List<CreateRoomInventoryResultDTO>>> Handle(GetRoomInventoryByIdQuery request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.RoomId, nameof(request.RoomId), true).Min(1).Max(10);

            if (validator.ContainsError())
            {
                return new QueryResult<List<CreateRoomInventoryResultDTO>>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var roomInventory =  await _context.RoomInventories
                .Include(c =>c.InventoryItem)
                .Where(c => c.RoomId == request.RoomId).ToListAsync();

            

            return new QueryResult<List<CreateRoomInventoryResultDTO>>
            {
               Response = roomInventory.Select(c => new CreateRoomInventoryResultDTO
               {
                   Id = c.Id,
                   Name = c.InventoryItem.Name,
                   InventoryItemId = c.InventoryItem.Id,
                   Quantity = c.InventoryItem.Quantity,
                   RoomId = request.RoomId,
               }).ToList()
            };
        }
    }
}
