using EnterprisePOS.API.Application.Queries.Inventory;
using EnterprisePOS.API.Application;
using EnterprisePOS.API.Helpers;
using EnterprisePOS.API.Models.DTO.Inventory;
using EnterprisePOS.API.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EnterprisePOS.API.Models.DTO.Room;
using EnterprisePOS.API.Application.Queries.Room.Housekeeping;
using EnterprisePOS.API.Application.Commands.Inventory;
using EnterprisePOS.API.Application.Commands.Room.Housekeeping;
using Microsoft.AspNetCore.Authorization;

namespace EnterprisePOS.API.Controllers
{
    [Authorize]
    [Route("Housekeeping")]
    public class HouseKeepingController : Controller
    {
        private readonly IMediator _mediator;

        public HouseKeepingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<QueryPageResult<List<CreateHousekeepingTasksResultDTO>>>> Get([FromQuery] long id, [FromQuery] int take)
        {
            var result = await _mediator.Send(new GetHousekeepingByRoomIdQuery(id, take));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpPost]
        public async Task<ActionResult<CommandResult<long>>> Create([FromBody] CreateHousekeepingTaskDTO model)
        {
            var result = await _mediator.Send(new CreateHousekeepingTaskCommand(model));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpPatch]
        public async Task<ActionResult<CommandResult<bool>>> Update([FromQuery] long id, [FromBody] CreateHousekeepingTaskDTO model)
        {
            var result = await _mediator.Send(new UpdateHouskeepingTaskCommand(id, model));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpDelete]
        public async Task<ActionResult<CommandResult<bool>>> Delete([FromQuery] long id)
        {
            var result = await _mediator.Send(new DeleteHousekeepingTasksCommand(id));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }
    }
}
