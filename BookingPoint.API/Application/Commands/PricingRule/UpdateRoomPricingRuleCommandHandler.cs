using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.PricingRule
{
    public class UpdateRoomPricingRuleCommandHandler: IRequestHandler<UpdateRoomPricingRuleCommand, CommandResult<bool>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public UpdateRoomPricingRuleCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<bool>> Handle(UpdateRoomPricingRuleCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsString(request.PricingRule.RuleName, nameof(request.PricingRule.RuleName), true).Min(1).Max(75);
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

            result.RoomId = request.PricingRule.RoomId;
            result.RuleName = request.PricingRule.RuleName;
            result.Description = request.PricingRule.Description;
            result.DiscountPercentage = request.PricingRule.DiscountPercentage;
            result.FixedPrice = request.PricingRule.FixedPrice;
            result.PriceMultiplier = request.PricingRule.PriceMultiplier;
            result.StartDate = request.PricingRule.StartDate;
            result.EndDate = request.PricingRule.EndDate;
            result.IsActive = request.PricingRule.IsActive;
            result.IsHolidayPromo = request.PricingRule.IsHolidayPromo;

            _context.RoomPricingRules.Update(result);

            await _context.SaveChangesAsync();

            return new CommandResult<bool> { Response = true };
        }
    }
}
