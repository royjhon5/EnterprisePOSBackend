using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room
{
    public class UpdateRoomCommandHandler : IRequestHandler<UpdateRoomCommand, CommandResult<bool>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public UpdateRoomCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<bool>> Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsString(request.Room.Name, nameof(request.Room.Name), true).Min(1).Max(175);
            validator.IsString(request.Room.Number, nameof(request.Room.Number), true).Min(1).Max(75);
            validator.IsString(request.Room.Type, nameof(request.Room.Type), true).Min(1).Max(75);
            validator.IsString(request.Room.Description!, nameof(request.Room.Description), true).Min(1).Max(250);
            validator.IsNumber(request.Room.Capacity, nameof(request.Room.Capacity), true).Min(1).Max(10);
            validator.IsDecimal(request.Room.BasePrice, nameof(request.Room.BasePrice), true).Min(1).Max(10);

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

            result.Name = request.Room.Name;
            result.Number = request.Room.Number;
            result.Description = request.Room.Description;
            result.Type = request.Room.Type;
            result.Description = request.Room.Description;
            result.BasePrice = request.Room.BasePrice;
            result.Ratings = request.Room.Ratings;

            _context.Rooms.Update(result);

            return new CommandResult<bool> { Response = true }; 
        }
    }
}
