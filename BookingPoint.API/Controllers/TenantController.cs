using EnterprisePOS.API.Application.Queries.Room;
using EnterprisePOS.API.Application;
using EnterprisePOS.API.Helpers;
using EnterprisePOS.API.Models.DTO.Room;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EnterprisePOS.API.Models.DTO.Tenant;
using EnterprisePOS.API.Application.Queries.Tenant;
using Microsoft.AspNetCore.Authorization;

namespace EnterprisePOS.API.Controllers
{
    [Authorize]
    [Route("Tenant")]
    public class TenantController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TenantController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<QueryResult<CreateTenantResultDTO>>> Get([FromQuery] string domain)
        {
            var result = await _mediator.Send(new GetTenantByDomainQuery(domain));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }
    }
}
