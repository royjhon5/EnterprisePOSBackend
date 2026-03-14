using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.AppSettings
{
    public class CreateAppSettingsCommandHandler : IRequestHandler<CreateAppSettingsCommand, CommandResult<long>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public CreateAppSettingsCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }
        public async Task<CommandResult<long>> Handle(CreateAppSettingsCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsString(request.AppSettings.HEADERCOLOR, nameof(request.AppSettings.HEADERCOLOR), true).Min(1).Max(175);
            validator.IsString(request.AppSettings.EMAILADDRESS, nameof(request.AppSettings.EMAILADDRESS), true).Min(1).Max(120);
            validator.IsString(request.AppSettings.CONTACTNUMBER, nameof(request.AppSettings.CONTACTNUMBER), true).Min(1).Max(75);

            if(validator.ContainsError())
            {
                return new CommandResult<long> 
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.AppSettings.AddAsync(new Domain.Entities.AppSettings.AppSettings()
            {
                HEADERCOLOR = request.AppSettings.HEADERCOLOR,
                HEADERERLOGO = request.AppSettings.HEADERERLOGO,
                PRIMARYCOLOR = request.AppSettings.PRIMARYCOLOR,
                SECONDARYCOLOR = request.AppSettings.SECONDARYCOLOR,
                TERTIARYCOLOR  = request.AppSettings.TERTIARYCOLOR,
                FOOTERCOLOR = request.AppSettings.FOOTERCOLOR,
                FOOTERLOGO = request.AppSettings.FOOTERLOGO,
                FAVICON = request.AppSettings.FAVICON,
                WEBSITETITLE = request.AppSettings.WEBSITETITLE,
                TERMSANDCONDITION = request.AppSettings.TERMSANDCONDITION,
                PRIVACYPOLICY = request.AppSettings.PRIVACYPOLICY,
                CONTACTNUMBER = request.AppSettings.CONTACTNUMBER,
                EMAILADDRESS = request.AppSettings.EMAILADDRESS,
            });

            await _context.SaveChangesAsync();

            return new CommandResult<long>
            {
                Response = result.Entity.Id,
            };
        }
    }
}
