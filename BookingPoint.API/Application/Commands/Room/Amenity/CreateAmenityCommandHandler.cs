using EnterprisePOS.API.Constants;
using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace EnterprisePOS.API.Application.Commands.Room.Amenity
{
    /// <summary>
    /// FACILITY – Represents room facilities.
    /// HIGHLIGHT - Represents room highlights.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="type"></param>
    /// <returns></returns>
    public class CreateAmenityCommandHandler : IRequestHandler<CreateAmenityCommand, CommandResult<long>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public CreateAmenityCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<long>> Handle(CreateAmenityCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsString(request.Amenity.Name, nameof(request.Amenity.Name), true).Min(1).Max(175);
            validator.IsNumber(request.Amenity.RoomId, nameof(request.Amenity.RoomId), true).Min(1).Max(10);
            validator.IsString(request.Type, nameof(request.Type), true).Min(1).Max(10);

            if (validator.ContainsError())
            {
                return new CommandResult<long>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            object? entity = null;

            switch (request.Type)
            {
                case AmenityStatus.FACILITY:
                    entity = await _context.Facilities.AddAsync(new Domain.Entities.Rooms.Facility
                    {
                        Name = request.Amenity.Name,
                        RoomId = request.Amenity.RoomId
                    });
                    break;
                case AmenityStatus.HIGHLIGHT:
                    entity = await _context.Highlights.AddAsync(new Domain.Entities.Rooms.Highlight
                    {
                        Name = request.Amenity.Name,
                        RoomId = request.Amenity.RoomId
                    });
                    break;
                default:
                    return new CommandResult<long>
                    {
                        StatusCode = System.Net.HttpStatusCode.BadRequest,
                        ValidatorError = new ValidationError
                        {
                            Message = $"Amenity type not found: {request.Type}. Please select {AmenityStatus.HIGHLIGHT} or {AmenityStatus.FACILITY}."
                        }
                    };
            }
            await _context.SaveChangesAsync();

            return new CommandResult<long>
            {
                Response = (entity as BaseEntity)?.Id ?? 0
            };
        }
    }
}

