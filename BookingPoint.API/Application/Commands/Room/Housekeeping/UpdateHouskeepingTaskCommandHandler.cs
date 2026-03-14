using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.Housekeeping
{
    public class UpdateHouskeepingTaskCommandHandler: IRequestHandler<UpdateHouskeepingTaskCommand, CommandResult<bool>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public UpdateHouskeepingTaskCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<bool>> Handle(UpdateHouskeepingTaskCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.Id, nameof(request.Id), true).Min(1).Max(75);
            validator.IsNumber(request.Housekeeping.RoomId, nameof(request.Housekeeping.RoomId), true).Min(1).Max(75);
            validator.IsString(request.Housekeeping.TaskType, nameof(request.Housekeeping.TaskType), true).Min(1).Max(125);
            validator.IsString(request.Housekeeping.ApplicationUserId, nameof(request.Housekeeping.ApplicationUserId), true).Min(1).Max(125);
            validator.IsString(request.Housekeeping.Status, nameof(request.Housekeeping.Status), true).Min(1).Max(75);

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

            result.TaskType = request.Housekeeping.TaskType;
            result.Notes = request.Housekeeping.Notes;
            result.ApplicationUserId = request.Housekeeping.ApplicationUserId;
            result.Status = request.Housekeeping.Status;
            result.CompletedDate = request.Housekeeping.CompletedDate;

            _context.HousekeepingTasks.Update(result);
            await _context.SaveChangesAsync();

            return new CommandResult<bool>
            {
                Response = true
            };
        }
    }
}
