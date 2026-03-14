using EnterprisePOS.API.Application;
using EnterprisePOS.API.Application.Commands.FileUpload;
using EnterprisePOS.API.Application.Commands.PricingRule;
using EnterprisePOS.API.Application.Commands.Room;
using EnterprisePOS.API.Application.Commands.Room.Amenity;
using EnterprisePOS.API.Application.Commands.Room.Comment;
using EnterprisePOS.API.Application.Commands.Room.Inventory;
using EnterprisePOS.API.Application.Commands.Room.InventoryUsage;
using EnterprisePOS.API.Application.Queries;
using EnterprisePOS.API.Application.Queries.Room;
using EnterprisePOS.API.Application.Queries.Room.Inventory;
using EnterprisePOS.API.Constants;
using EnterprisePOS.API.Helpers;
using EnterprisePOS.API.Models.DTO.Inventory;
using EnterprisePOS.API.Models.DTO.PricingRule;
using EnterprisePOS.API.Models.DTO.Room;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace EnterprisePOS.API.Controllers
{
    /// <summary>
    /// FOR ADMIN TO STAFF MANAGEMENT
    /// </summary>
    [Authorize]
    [Route("Room")]
    public class RoomController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RoomController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<QueryResult<CreateRoomResultDTO>>> Get([FromQuery] DateTimeOffset startDate, 
            [FromQuery] DateTimeOffset endDate,
            [FromQuery] int take = 75)
        {
            var result = await _mediator.Send(new GetRoomsBySearchQuery(startDate, endDate, take));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpPost]
        public async Task<ActionResult<QueryResult<CreateRoomResultDTO>>> Create([FromBody] CreateRoomDTO model)
        {
            var result = await _mediator.Send(new CreateRoomCommand(model));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpPatch]
        public async Task<ActionResult<CommandResult<bool>>> Update([FromQuery] long id, [FromBody] CreateRoomDTO model)
        {
            var result = await _mediator.Send(new UpdateRoomCommand(id, model));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpPatch("status")]
        public async Task<ActionResult<CommandResult<bool>>> UpdateStatus([FromQuery] long id, [FromQuery] string status)
        {
            var result = await _mediator.Send(new UpdateRoomStatusCommand(id, status));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpDelete]
        public async Task<ActionResult<CommandResult<bool>>> Delete([FromQuery] long id)
        {
            var result = await _mediator.Send(new DeleteRoomCommand(id));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        /// <summary>
        /// Creates a new amenity record.
        /// </summary>
        /// <param name="type">
        /// The type of amenity to create. Allowed values:
        /// <list type="bullet">
        /// <item><description><b>FACILITY</b> – Represents room facilities.</description></item>
        /// <item><description><b>HIGHLIGHT</b> – Represents room highlights.</description></item>
        /// </list>
        /// </param>
        /// <param name="model">The amenity details.</param>
        /// <returns>Returns the ID of the created amenity.</returns>
        [HttpPost("amenity")]
        public async Task<ActionResult<CommandResult<long>>> CreateAmenity([FromQuery] string type, [FromBody] CreateAmenitiesDTO model)
        {
            var result = await _mediator.Send(new CreateAmenityCommand(model, type));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        /// <summary>
        /// Delete an amenity record.
        /// </summary>
        /// <param name="type">
        /// The type of amenity to delete. Allowed values:
        /// <list type="bullet">
        /// <item><description><b>FACILITY</b> – Represents room facilities.</description></item>
        /// <item><description><b>HIGHLIGHT</b> – Represents room highlights.</description></item>
        /// </list>
        /// </param>
        /// <returns>Returns the Status of the delete amenity.</returns>
        [HttpDelete("amenity")]
        public async Task<ActionResult<CommandResult<bool>>> DeleteAmenity([FromQuery] int id, [FromQuery] string type)
        {
            var result = await _mediator.Send(new DeleteAmenityCommand(id, type));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        /// <summary>
        /// Patch an amenity record.
        /// </summary>
        /// <param name="type">
        /// The type of amenity to patch. Allowed values:
        /// <list type="bullet">
        /// <item><description><b>FACILITY</b> – Represents room facilities.</description></item>
        /// <item><description><b>HIGHLIGHT</b> – Represents room highlights.</description></item>
        /// </list>
        /// </param>
        /// <returns>Returns the Status of the patch amenity.</returns>
        [HttpPatch("amenity")]
        public async Task<ActionResult<CommandResult<bool>>> UpdateAmenity([FromQuery] int id, [FromQuery] string name, [FromQuery] string type)
        {
            var result = await _mediator.Send(new UpdateAmenityCommand(id, name, type));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpPost("comment")]
        public async Task<ActionResult<CommandResult<bool>>> CreateComment([FromQuery] int roomId, [FromQuery] string name)
        {
            var result = await _mediator.Send(new CreateRoomCommentCommand(roomId, name));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpDelete("comment")]
        public async Task<ActionResult<CommandResult<bool>>> DeleteComment([FromQuery] int roomId)
        {
            var result = await _mediator.Send(new DeleteRoomCommentCommand(roomId));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        /// <summary>
        /// Create file upload to ROOMFOLDER
        /// </summary>
        /// <param name="roomId"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost("images")]
        public async Task<ActionResult<CommandResult<string>>> Create([FromQuery] int roomId, IFormFile file)
        {
            var result = await _mediator.Send(new CreateRoomFileUploadCommand(roomId, file, RoomFolderType.ROOMFOLDER));
           
            return ResultHelper.ToObjectResult(result.Response, result.StatusCode);
        }

        [HttpPost("inventory")]
        public async Task<ActionResult<CommandResult<bool>>> Create([FromBody] CreateRoomInventoryDTO model)
        {
            var result = await _mediator.Send(new CreateRoomInventoryCommand(model));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpDelete("inventory")]
        public async Task<ActionResult<CommandResult<bool>>> DeleteRoomInventory([FromQuery] long id)
        {
            var result = await _mediator.Send(new DeleteRoomInventoryCommand(id));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpPatch("inventory")]
        public async Task<ActionResult<CommandResult<bool>>> UpdateRoomInventory([FromQuery] long id, [FromBody] CreateRoomInventoryDTO model)
        {
            var result = await _mediator.Send(new UpdateRoomInventoryCommand(id, model));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpGet("inventory")]
        public async Task<ActionResult<CommandResult<bool>>> GetRoomInventory([FromQuery] long roomId)
        {
            var result = await _mediator.Send(new GetRoomInventoryByIdQuery(roomId));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        [HttpPost("inventory-usage")]
        public async Task<ActionResult<CommandResult<bool>>> CreateInventoryUsage([FromQuery] long roomInventoryId, [FromBody] CreateInventoryUsageDTO model)
        {
            var result = await _mediator.Send(new CreateRoomInventoryUsageCommand(roomInventoryId, model));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }

        /// <summary>
        /// Operation: '+' adds to the quantity, '-' subtracts from the quantity.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        [HttpPatch("inventory-usage")]
        public async Task<ActionResult<CommandResult<bool>>> UpdateInventoryUsage([FromQuery] long id, 
        [FromQuery] long roomInventoryId,
        [FromBody] CreateInventoryUsageDTO model,
        [FromQuery] string operation = "-")
        {
            var result = await _mediator.Send(new UpdateRoomInventoryUsageCommand(id, roomInventoryId,
                model, operation));

            return ResultHelper.ToObjectResult(result, result.StatusCode);
        }
    }
}
