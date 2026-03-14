using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.Housekeeping
{
    public class DeleteHousekeepingTasksCommandHandler:IRequestHandler<DeleteHousekeepingTasksCommand, CommandResult<bool>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public DeleteHousekeepingTasksCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<bool>> Handle(DeleteHousekeepingTasksCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.Id, nameof(request.Id), true).Min(1).Max(10);

            if (validator.ContainsError())
            {
                return new CommandResult<bool>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.HousekeepingTasks.FindAsync(request.Id);

            if (result is null) return new CommandResult<bool>
            {
                StatusCode = System.Net.HttpStatusCode.BadRequest,
                ValidatorError = new Constants.ValidationError
                {
                    Message = "Record not found!"
                }
            };

            result.IsDeleted = true;
            _context.HousekeepingTasks.Update(result);
            await _context.SaveChangesAsync();

            return new CommandResult<bool> { Response = true };
        }
    }
}
