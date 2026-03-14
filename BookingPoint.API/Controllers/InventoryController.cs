using EnterprisePOS.API.Application.Queries.PricingRule;
using EnterprisePOS.API.Application;
using EnterprisePOS.API.Helpers;
using EnterprisePOS.API.Models.DTO.PricingRule;
using EnterprisePOS.API.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EnterprisePOS.API.Models.DTO.Inventory;
using EnterprisePOS.API.Application.Queries.Inventory;
using EnterprisePOS.API.Application.Commands.PricingRule;
using EnterprisePOS.API.Application.Commands.Inventory;
using EnterprisePOS.API.Application.Queries.Inventory.Usage;

namespace EnterprisePOS.API.Controllers
{
    [Authorize]
    [Route("Inventory")]
    public class InventoryController : Controller
    {
        private readonly IMediator _mediator;

        public InventoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<QueryPageResult<List<CreateInvtentoryItemResultDTO>>>> Get([FromQuery] string searchKey, [FromQuery] ExtendedParameters extendedParameters)
        {
            var result = await _mediator.Send(new GetInventoryItemBySearchKeyQuery(searchKey, extendedParameters));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpPost]
        public async Task<ActionResult<CommandResult<long>>> Create([FromBody] CreateInvtentoryItemDTO model)
        {
            var result = await _mediator.Send(new CreateInventoryItemCommand(model));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpPatch]
        public async Task<ActionResult<CommandResult<bool>>> Update([FromQuery] long id, [FromBody] UpdateInventoryItemDTO model)
        {
            var result = await _mediator.Send(new UpdateInventoryItemCommand(id, model));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpDelete]
        public async Task<ActionResult<CommandResult<bool>>> Delete([FromQuery] long id)
        {
            var result = await _mediator.Send(new DeleteInventoryItemCommand(id));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpGet("usage")]
        public async Task<ActionResult<QueryResult<List<CreateInventoryUsageResultDTO>>>> GetInventoryUsage([FromQuery] long inventoryItemId)
        {
            var result = await _mediator.Send(new GetInventoryUsageByInventoryItemIdQuery(inventoryItemId));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }
    }
}
