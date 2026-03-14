using BookingPoint.API.Constants;
using BookingPoint.API.Domain.DatabaseContext;
using BookingPoint.API.Services;
using BookingPoint.API.Services.Validations.Props;
using MediatR;
using static Dapper.SqlMapper;

namespace BookingPoint.API.Application.Commands.Room.Amenity
{
    /// <summary>
    /// FACILITY – Represents room facilities.
    /// HIGHLIGHT - Represents room highlights.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="type"></param>
    /// <returns></returns>
    public class DeleteAmenityCommandHandler : IRequestHandler<DeleteAmenityCommand, CommandResult<bool>>, IMediatorHandler
    {
        private readonly BookingPointDbContext _context;

        public DeleteAmenityCommandHandler(BookingPointDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<bool>> Handle(DeleteAmenityCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.Id, nameof(request.Id), true).Min(1).Max(10);
            validator.IsString(request.Type, nameof(request.Type), true).Min(1).Max(10);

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
                    facilityEntity.IsDeleted = true;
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
                    highlightEntity.IsDeleted = true;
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
