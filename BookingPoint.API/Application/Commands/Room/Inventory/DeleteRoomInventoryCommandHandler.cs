using BookingPoint.API.Application.Commands.PricingRule;
using BookingPoint.API.Domain.DatabaseContext;
using BookingPoint.API.Services;
using BookingPoint.API.Services.Validations.Props;
using MediatR;

namespace BookingPoint.API.Application.Commands.Room.Inventory
{
    public record DeleteRoomInventoryCommandHandler: IRequestHandler<DeleteRoomInventoryCommand, CommandResult<bool>>, IMediatorHandler
    {
        private readonly BookingPointDbContext _context;

        public DeleteRoomInventoryCommandHandler(BookingPointDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<bool>> Handle(DeleteRoomInventoryCommand request, CancellationToken cancellationToken)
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

            var result = await _context.RoomInventories.FindAsync(request.Id);

            if (result is null) return new CommandResult<bool>
            {
                StatusCode = System.Net.HttpStatusCode.BadRequest,
                ValidatorError = new Constants.ValidationError
                {
                    Message = "Record not found!"
                }
            };

            result.IsDeleted = true;
            _context.RoomInventories.Update(result);
            await _context.SaveChangesAsync();

            return new CommandResult<bool> { Response = true };
        }
    }
}
