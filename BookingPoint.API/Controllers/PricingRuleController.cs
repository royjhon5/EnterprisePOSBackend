using BookingPoint.API.Application.Queries.Room;
using BookingPoint.API.Application;
using BookingPoint.API.Helpers;
using BookingPoint.API.Models.DTO.Room;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BookingPoint.API.Application.Queries.PricingRule;
using BookingPoint.API.Models;
using BookingPoint.API.Models.DTO.PricingRule;
using BookingPoint.API.Application.Commands.PricingRule;
using Microsoft.AspNetCore.Authorization;

namespace BookingPoint.API.Controllers
{
    [Authorize]
    [Route("PricingRule")]
    public class PricingRuleController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PricingRuleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<QueryPageResult<List<CreatePricingRuleResultDTO>>>> Get([FromQuery] string searchKey, [FromQuery] ExtendedParameters extendedParameters)
        {
            var result = await _mediator.Send(new GetRoomPricingRuleBySearchQuery(searchKey, extendedParameters));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpPost]
        public async Task<ActionResult<CommandResult<long>>> Create([FromBody] CreatePricingRuleDTO model)
        {
            var result = await _mediator.Send(new CreateRoomPricingRuleCommand(model));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpPatch]
        public async Task<ActionResult<CommandResult<bool>>> Update([FromQuery] long id, [FromBody] CreatePricingRuleDTO model)
        {
            var result = await _mediator.Send(new UpdateRoomPricingRuleCommand(id, model));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpDelete]
        public async Task<ActionResult<CommandResult<bool>>> Delete([FromQuery] long id)
        {
            var result = await _mediator.Send(new DeleteRoomPricingRuleCommand(id));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }
    }
}
