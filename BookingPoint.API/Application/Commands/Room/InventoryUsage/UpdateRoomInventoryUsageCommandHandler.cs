using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnterprisePOS.API.Application.Commands.Room.InventoryUsage
{
    public class UpdateRoomInventoryUsageCommandHandler: IRequestHandler<UpdateRoomInventoryUsageCommand, CommandResult<bool>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public UpdateRoomInventoryUsageCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<bool>> Handle(UpdateRoomInventoryUsageCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.Id, nameof(request.Id), true).Min(1).Max(10);
            validator.IsNumber(request.InventoryUsage.InventoryItemId, nameof(request.InventoryUsage.InventoryItemId), true).Min(1).Max(10);
            validator.IsNumber(request.InventoryUsage.QuantityUsed, nameof(request.InventoryUsage.QuantityUsed), true).Min(1).Max(10);
            validator.IsDateTimeOffset(request.InventoryUsage.UsedDate, nameof(request.InventoryUsage.UsedDate), true);

            if (validator.ContainsError())
            {
                return new CommandResult<bool>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.InventoryUsages.FindAsync(request.Id);
            if (result is null) return new CommandResult<bool>
            {
                StatusCode = System.Net.HttpStatusCode.BadRequest,
                ValidatorError = new Constants.ValidationError
                {
                    Message = "Record not found!"
                }
            };

            var roomItem = await _context.RoomInventories
                .Include(c => c.InventoryItem)
                .FirstOrDefaultAsync(c => c.Id == request.RoomInventoryId);

            if (roomItem is null)
            {
                return new CommandResult<bool>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = new Constants.ValidationError
                    {
                        Message = "Room inventory item not found."
                    }
                };
            }
            if (roomItem.Quantity < request.InventoryUsage.QuantityUsed)
            {
                return new CommandResult<bool>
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
                return new CommandResult<bool>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = new Constants.ValidationError
                    {
                        Message = $"Inventory Item: Existing quantity ({roomItem.InventoryItem.Quantity}) for '{roomItem.InventoryItem.Name}' is not enough for the requested usage ({request.InventoryUsage.QuantityUsed})."
                    }
                };
            }

            if (request.Operation.Equals("-", StringComparison.OrdinalIgnoreCase))
            {
                roomItem.Quantity -= request.InventoryUsage.QuantityUsed;
                roomItem.InventoryItem.Quantity -= request.InventoryUsage.QuantityUsed;
            }
            else
            {
                roomItem.Quantity += request.InventoryUsage.QuantityUsed;
                roomItem.InventoryItem.Quantity += request.InventoryUsage.QuantityUsed;
            }

            _context.RoomInventories.Update(roomItem);
            _context.InventoryItems.Update(roomItem.InventoryItem);
            await _context.SaveChangesAsync();

            return new CommandResult<bool> { Response = true };
        }
    }
}
