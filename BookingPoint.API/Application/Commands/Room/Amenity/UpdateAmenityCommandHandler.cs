using EnterprisePOS.API.Constants;
using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.Amenity
{
    /// <summary>
    /// FACILITY – Represents room facilities.
    /// HIGHLIGHT - Represents room highlights.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="type"></param>
    /// <returns></returns>
    public class UpdateAmenityCommandHandler : IRequestHandler<UpdateAmenityCommand, CommandResult<bool>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public UpdateAmenityCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<bool>> Handle(UpdateAmenityCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.Id, nameof(request.Id), true).Min(1).Max(10);
            validator.IsString(request.Name, nameof(request.Name), true).Min(1).Max(175);

            if (validator.ContainsError())
            {
                return new CommandResult<bool>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            switch (request.Type)
            {
                case AmenityStatus.FACILITY:
                    var facilityEntity = await _context.Facilities.FindAsync(request.Id);
                    if (facilityEntity is null) return new CommandResult<bool>
                    {
                        StatusCode = System.Net.HttpStatusCode.BadRequest,
                        ValidatorError = new ValidationError
                        {
                            Message = "Record not found!"
                        }
                    };
                    facilityEntity.Name = request.Name;
                    _context.Facilities.Update(facilityEntity);
                    break;
                case AmenityStatus.HIGHLIGHT:
                    var highlightEntity = await _context.Highlights.FindAsync(request.Id);
                    if (highlightEntity is null) return new CommandResult<bool>
                    {
                        StatusCode = System.Net.HttpStatusCode.BadRequest,
                        ValidatorError = new ValidationError
                        {
                            Message = "Record not found!"
                        }
                    };
                    highlightEntity.Name = request.Name;
                    _context.Highlights.Update(highlightEntity);    
                    break;
                default:
                    return new CommandResult<bool>
                    {
                        StatusCode = System.Net.HttpStatusCode.BadRequest,
                        ValidatorError = new ValidationError
                        {
                            Message = $"Amenity type not found: {request.Type}. Please select {AmenityStatus.HIGHLIGHT} or {AmenityStatus.FACILITY}."
                        }
                    };
            }

            await _context.SaveChangesAsync();

            return new CommandResult<bool> { Response = true };
        }
    }
}
