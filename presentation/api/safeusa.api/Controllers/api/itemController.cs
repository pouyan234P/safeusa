using MediatR;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using safeusa.application.Feature.itemFeature.request.Commands;
using safeusa.application.Feature.itemFeature.request.Queries;
using safeusa.application.DTO.Items;

namespace safeusa.api.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class itemController : ControllerBase
    {
        private readonly IMediator _mediator;

        public itemController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("addItem")]
        public async Task<IActionResult> addItem([FromBody]setItemDTO myitemDTO)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
                return Unauthorized();

            try
            {
                var command = new createItemCommand
                {
                    itemDTO = myitemDTO,
                    UserId = userId
                };
                var result=await _mediator.Send(command);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest();
            }
        }

        [HttpGet("getitem/{id}")]
        public async Task<IActionResult> getitem(int id)
        {
            try
            {
                var result = await _mediator.Send(new getItemRequest
                {
                    id = id
                });
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest();
            }
        }

        [HttpGet("getAllItem/{userid}")]
        public async Task<IActionResult> getAllItem(int userid)
        {
            try
            {
                var result = await _mediator.Send(new getAllItemRequest
                {
                    id = userid
                });
                return Ok(result);

            }
            catch(Exception e)
            {
                return NotFound();
            }
        }
    }
}
