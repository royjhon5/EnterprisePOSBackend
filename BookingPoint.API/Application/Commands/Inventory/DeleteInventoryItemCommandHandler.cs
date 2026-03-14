using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Inventory
{
    public class DeleteInventoryItemCommandHandler : IRequestHandler<DeleteInventoryItemCommand, CommandResult<bool>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public DeleteInventoryItemCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<bool>> Handle(DeleteInventoryItemCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.Id, nameof(request.Id), true).Min(1).Max(75);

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

            result.IsDeleted = true;
            _context.InventoryItems.Update(result);
            _context.SaveChanges();

            return new CommandResult<bool> { Response = true };
        }
    }
}
