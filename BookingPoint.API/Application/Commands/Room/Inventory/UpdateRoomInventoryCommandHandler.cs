using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.Inventory
{
    public class UpdateRoomInventoryCommandHandler : IRequestHandler<UpdateRoomInventoryCommand, CommandResult<bool>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public UpdateRoomInventoryCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<bool>> Handle(UpdateRoomInventoryCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.RoomInventory.RoomId, nameof(request.RoomInventory.RoomId), true).Min(1).Max(10);
            validator.IsNumber(request.RoomInventory.InventoryItemId, nameof(request.RoomInventory.InventoryItemId), true).Min(1).Max(10);
            validator.IsNumber(request.RoomInventory.Quantity, nameof(request.RoomInventory.Quantity), true).Min(1).Max(10);

            if (validator.ContainsError())
            {
                return new CommandResult<bool>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.RoomInventories.FindAsync(request.Id);

            if (result is null)
            {
                return new CommandResult<bool>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = new Constants.ValidationError
                    {
                        Message = "Record not found!"
                    }
                };
            }

            result.Quantity = request.RoomInventory.Quantity;
            _context.RoomInventories.Update(result);

            return new CommandResult<bool> { Response = true };
        }
    }
}
