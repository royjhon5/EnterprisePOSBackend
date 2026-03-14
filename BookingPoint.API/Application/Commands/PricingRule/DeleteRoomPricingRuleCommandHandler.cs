using BookingPoint.API.Domain.DatabaseContext;
using BookingPoint.API.Services;
using BookingPoint.API.Services.Validations.Props;
using MediatR;

namespace BookingPoint.API.Application.Commands.PricingRule
{
    public class DeleteRoomPricingRuleCommandHandler : IRequestHandler<DeleteRoomPricingRuleCommand, CommandResult<bool>>, IMediatorHandler
    {
        private readonly BookingPointDbContext _context;

        public DeleteRoomPricingRuleCommandHandler(BookingPointDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<bool>> Handle(DeleteRoomPricingRuleCommand request, CancellationToken cancellationToken)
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

            var result = await _context.RoomPricingRules.FindAsync(request.Id);

            if (result is null) return new CommandResult<bool>
            {
                StatusCode = System.Net.HttpStatusCode.BadRequest,
                ValidatorError = new Constants.ValidationError
                {
                    Message = "Record not found!"
                }
            };

            result.IsDeleted = true;
            _context.RoomPricingRules.Update(result);
            await _context.SaveChangesAsync();

            return new CommandResult<bool> { Response = true };
        }
    }
}
