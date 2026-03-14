using BookingPoint.API.Application.Commands.User;
using BookingPoint.API.Application;
using BookingPoint.API.Helpers;
using BookingPoint.API.Models.DTO.User;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BookingPoint.API.Controllers
{
    [Route("Auth")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        [EnableRateLimiting("login-fixed")]
        public async Task<ActionResult<CommandResult<LoginUserDTO>>> Login([FromBody] LoginCredentialDTO model)
        {
            var result = await _mediator.Send(new LoginUserCommand(model) { });

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }
    }
}
