using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Inventory
{
    public class CreateInventoryItemCommandHandler : IRequestHandler<CreateInventoryItemCommand, CommandResult<long>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public CreateInventoryItemCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<long>> Handle(CreateInventoryItemCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.Inventory.TenantId, nameof(request.Inventory.TenantId), true).Min(1).Max(75);
            validator.IsString(request.Inventory.Name, nameof(request.Inventory.Name), true).Min(1).Max(175);
            validator.IsString(request.Inventory.Category, nameof(request.Inventory.Category), true).Min(1).Max(175);
            validator.IsNumber(request.Inventory.Quantity, nameof(request.Inventory.Quantity), true).Min(1).Max(75);
            validator.IsString(request.Inventory.Unit, nameof(request.Inventory.Unit), true).Min(1).Max(75);
            validator.IsNumber(request.Inventory.ReorderLevel, nameof(request.Inventory.ReorderLevel), true).Min(1).Max(75);

            if (validator.ContainsError())
            {
                return new CommandResult<long>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.InventoryItems.AddAsync(new Domain.Entities.Inventories.InventoryItem()
            {
                TenantId = request.Inventory.TenantId,
                Name = request.Inventory.Name,
                Category = request.Inventory.Category,
                Quantity = request.Inventory.Quantity,
                Unit = request.Inventory.Unit,
                ReorderLevel = request.Inventory.ReorderLevel,
            });

            await _context.SaveChangesAsync();

            return new CommandResult<long>
            {
                Response = result.Entity.Id
            };
        }
    }
}
