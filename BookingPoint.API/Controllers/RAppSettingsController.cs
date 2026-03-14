using BookingPoint.API.Application.Commands.Room;
using BookingPoint.API.Application;
using BookingPoint.API.Helpers;
using BookingPoint.API.Models.DTO.Room;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BookingPoint.API.Models.DTO.AppSettings;
using BookingPoint.API.Application.Commands.AppSettings;
using Microsoft.AspNetCore.Authorization;

namespace BookingPoint.API.Controllers
{
    /// <summary>
    /// FOR ADMIN TO STAFF MANAGEMENT
    /// </summary>
    [Authorize]
    [Route("AppSettings")]
    [ApiController]
    public class RAppSettingsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RAppSettingsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<QueryResult<AppSettingsDTO>>> Create([FromBody] AppSettingsDTO model)
        {
            var result = await _mediator.Send(new CreateAppSettingsCommand(model));
            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [Authorize]
        [HttpPatch]
        public async Task<ActionResult<CommandResult<bool>>> Update([FromQuery] long id, [FromBody] UpdateAppSettingsDTO model)
        {
            var result = await _mediator.Send(new UpdateAppSettingsHeaderColorCommand(id, model));
            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }



    }
}
