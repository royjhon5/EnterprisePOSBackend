using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnterprisePOS.API.Application.Commands.Room.InventoryUsage
{
    public class CreateRoomInventoryUsageCommandHandler: IRequestHandler<CreateRoomInventoryUsageCommand, CommandResult<long>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public CreateRoomInventoryUsageCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<long>> Handle(CreateRoomInventoryUsageCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.InventoryUsage.InventoryItemId, nameof(request.InventoryUsage.InventoryItemId), true).Min(1).Max(10);
            validator.IsNumber(request.InventoryUsage.QuantityUsed, nameof(request.InventoryUsage.QuantityUsed), true).Min(1).Max(10);
            validator.IsDateTimeOffset(request.InventoryUsage.UsedDate, nameof(request.InventoryUsage.UsedDate), true);

            if (validator.ContainsError())
            {
                return new CommandResult<long>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var roomItem = await _context.RoomInventories
                .Include(c => c.InventoryItem)
                .FirstOrDefaultAsync(c => c.Id == request.RoomInventoryId);

            if (roomItem is null || roomItem.InventoryItem is null)
            {
                return new CommandResult<long>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = new Constants.ValidationError
                    {
                        Message = "Room inventory item or inventory item not found. Please make sure it exists."
                    }
                };
            }

            if (roomItem.Quantity < request.InventoryUsage.QuantityUsed)
            {
                return new CommandResult<long>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = new Constants.ValidationError
                    {
                        Message = $"Room Inventory: Existing quantity ({roomItem.Quantity}) for '{roomItem.InventoryItem.Name}' is not enough for the requested usage ({request.InventoryUsage.QuantityUsed})."
                    }
                };
            }
            if (roomItem.InventoryItem.Quantity < request.InventoryUsage.QuantityUsed)
            {
                return new CommandResult<long>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = new Constants.ValidationError
                    {
                        Message = $"Inventory Item: Existing quantity ({roomItem.InventoryItem.Quantity}) for '{roomItem.InventoryItem.Name}' is not enough for the requested usage ({request.InventoryUsage.QuantityUsed})."
                    }
                };
            }

            roomItem.Quantity -= request.InventoryUsage.QuantityUsed;
            roomItem.InventoryItem.Quantity -= request.InventoryUsage.QuantityUsed;

            _context.RoomInventories.Update(roomItem);
            _context.InventoryItems.Update(roomItem.InventoryItem);

            var inventoryUsage = new Domain.Entities.Inventories.InventoryUsage
            {
                InventoryItemId = request.InventoryUsage.InventoryItemId,
                RoomId = request.InventoryUsage.RoomId,
                HousekeepingTaskId = request.InventoryUsage.HousekeepingTaskId,
                QuantityUsed = request.InventoryUsage.QuantityUsed,
                UsedDate = request.InventoryUsage.UsedDate,
                Notes = request.InventoryUsage.Notes
            };

            await _context.InventoryUsages.AddAsync(inventoryUsage);
            await _context.SaveChangesAsync();

            return new CommandResult<long>
            {
                Response = inventoryUsage.Id
            };
        }
    }
}
