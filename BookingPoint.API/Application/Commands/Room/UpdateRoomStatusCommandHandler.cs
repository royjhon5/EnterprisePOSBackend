using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room
{
    public class UpdateRoomStatusCommandHandler : IRequestHandler<UpdateRoomStatusCommand, CommandResult<bool>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public UpdateRoomStatusCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<bool>> Handle(UpdateRoomStatusCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.Id, nameof(request.Id), true).Min(1).Max(10);
            validator.IsString(request.Status, nameof(request.Status), true).Min(1).Max(25);

            if (validator.ContainsError())
            {
                return new CommandResult<bool>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.Rooms.FindAsync(request.Id);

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

            result.Status = request.Status;
            _context.Rooms.Update(result);

            return new CommandResult<bool> { Response = true };
        }
    }
}
