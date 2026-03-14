using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Inventory
{
    public class UpdateInventoryItemCommandHandler: IRequestHandler<UpdateInventoryItemCommand, CommandResult<bool>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public UpdateInventoryItemCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<bool>> Handle(UpdateInventoryItemCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.Id, nameof(request.Id), true).Min(1).Max(75);
            validator.IsString(request.Inventory.Name, nameof(request.Inventory.Name), true).Min(1).Max(175);
            validator.IsString(request.Inventory.Category, nameof(request.Inventory.Category), true).Min(1).Max(175);
            validator.IsNumber(request.Inventory.Quantity, nameof(request.Inventory.Quantity), true).Min(1).Max(75);
            validator.IsString(request.Inventory.Unit, nameof(request.Inventory.Unit), true).Min(1).Max(75);
            validator.IsNumber(request.Inventory.ReorderLevel, nameof(request.Inventory.ReorderLevel), true).Min(1).Max(75);

            if (validator.ContainsError())
            {
                return new CommandResult<bool>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.InventoryItems.FindAsync(request.Id);

            if (result is null) return new CommandResult<bool>
            {
                StatusCode = System.Net.HttpStatusCode.BadRequest,
                ValidatorError = new Constants.ValidationError
                { 
                    Message = "Record not found!"
                }
            };

            result.Name = request.Inventory.Name;
            result.Category = request.Inventory.Category;
            result.Quantity = request.Inventory.Quantity;
            result.Unit = request.Inventory.Unit;
            result.ReorderLevel = request.Inventory.ReorderLevel;
            _context.InventoryItems.Update(result);
            _context.SaveChanges();

            return new CommandResult<bool> { Response = true };
        }
    }
}
