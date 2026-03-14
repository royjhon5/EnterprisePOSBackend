using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.AppSettings
{
    public class UpdateAppSettingsHeaderColorCommandHandler : IRequestHandler<UpdateAppSettingsHeaderColorCommand, CommandResult<bool>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public UpdateAppSettingsHeaderColorCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }
        public async Task<CommandResult<bool>> Handle(UpdateAppSettingsHeaderColorCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsString(request.UpdateAppSettings.HEADERCOLOR, nameof(request.UpdateAppSettings.HEADERCOLOR), true).Min(1).Max(175);
            if (validator.ContainsError())
            {
                return new CommandResult<bool>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.AppSettings.FindAsync(request.Id);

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

            result.HEADERCOLOR = request.UpdateAppSettings.HEADERCOLOR;

            _context.AppSettings.Update(result);

            return new CommandResult<bool> { Response = true };
        }
    }
}


