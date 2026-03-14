using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.PricingRule
{
    public class CreateRoomPricingRuleCommandHandler : IRequestHandler<CreateRoomPricingRuleCommand, CommandResult<long>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public CreateRoomPricingRuleCommandHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<long>> Handle(CreateRoomPricingRuleCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsString(request.PricingRule.RuleName, nameof(request.PricingRule.RuleName), true).Min(1).Max(75);

            if (validator.ContainsError())
            {
                return new CommandResult<long>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.RoomPricingRules.AddAsync(new Domain.Entities.PricingRules.RoomPricingRule()
            {
               TenantId = request.PricingRule.TenantId,
               RoomId = request.PricingRule.RoomId,
               RuleName = request.PricingRule.RuleName,
               Description = request.PricingRule.Description,
               DiscountPercentage = request.PricingRule.DiscountPercentage,
               FixedPrice = request.PricingRule.FixedPrice,
               PriceMultiplier = request.PricingRule.PriceMultiplier,
               StartDate = request.PricingRule.StartDate,
               EndDate = request.PricingRule.EndDate,
               IsActive = request.PricingRule.IsActive,
               IsHolidayPromo = request.PricingRule.IsHolidayPromo,
            });

            await _context.SaveChangesAsync();

            return new CommandResult<long>
            {
                Response = result.Entity.Id
            };
        }
    }
}
