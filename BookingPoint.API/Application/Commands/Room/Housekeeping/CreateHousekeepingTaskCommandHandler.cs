using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.Housekeeping
{
    public class CreateHousekeepingTaskCommandHandler: IRequestHandler<CreateHousekeepingTaskCommand, CommandResult<long>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public CreateHousekeepingTaskCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<long>> Handle(CreateHousekeepingTaskCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.Housekeeping.RoomId, nameof(request.Housekeeping.RoomId), true).Min(1).Max(75);
            validator.IsString(request.Housekeeping.TaskType, nameof(request.Housekeeping.TaskType), true).Min(1).Max(125);
            validator.IsString(request.Housekeeping.ApplicationUserId, nameof(request.Housekeeping.ApplicationUserId), true).Min(1).Max(125);
            validator.IsString(request.Housekeeping.Status, nameof(request.Housekeeping.Status), true).Min(1).Max(75);

            if (validator.ContainsError())
            {
                return new CommandResult<long>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.HousekeepingTasks.AddAsync(new Domain.Entities.Rooms.HousekeepingTask()
            {
                RoomId = request.Housekeeping.RoomId,
                ApplicationUserId = request.Housekeeping.ApplicationUserId,
                TaskType = request.Housekeeping.TaskType,
                Status = request.Housekeeping.Status,
                Notes = request.Housekeeping.Notes,
                CompletedDate = request.Housekeeping.CompletedDate,
            });
            await _context.SaveChangesAsync();

            return new CommandResult<long>
            {
                Response = result.Entity.Id
            };
        }
    }
}
