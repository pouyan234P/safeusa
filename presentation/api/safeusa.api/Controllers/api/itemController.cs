using MediatR;
using Microsoft.AspNetCore.Mvc;
<<<<<<< HEAD
=======
using safeusa.api.Extensions;
using safeusa.application.DTO;
>>>>>>> fb66dee1e818c1a8315d156a445b8670641d0779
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

        // GET api/item → my items
        [HttpGet]
        public async Task<IActionResult> getMyItems()
        {
            var result = await _mediator.Send(new getAllItemRequest { UserId = User.GetUserId() });
            return Ok(result);
        }

        // GET api/item/{publicId}
        [HttpGet("{publicId:guid}")]
        public async Task<IActionResult> getItem(Guid publicId)
        {
            var result = await _mediator.Send(new getItemRequest { PublicId = publicId, UserId = User.GetUserId() });
            return Ok(result);
        }

        // POST api/item
        [HttpPost]
        public async Task<IActionResult> addItem([FromBody] setItemDTO itemDTO)
        {
            var result = await _mediator.Send(new createItemCommand { itemDTO = itemDTO, UserId = User.GetUserId() });
            return CreatedAtAction(nameof(getItem), new { publicId = result.publicId }, result);
        }

        // PUT api/item/{publicId}
        [HttpPut("{publicId:guid}")]
        public async Task<IActionResult> updateItem(Guid publicId, [FromBody] setItemDTO itemDTO)
        {
            var result = await _mediator.Send(new updateItemCommand
            {
                PublicId = publicId,
                itemDTO = itemDTO,
                UserId = User.GetUserId()
            });
            return Ok(result);
        }

        // DELETE api/item/{publicId} → soft delete
        [HttpDelete("{publicId:guid}")]
        public async Task<IActionResult> removeItem(Guid publicId)
        {
            var result = await _mediator.Send(new removeItemCommand { PublicId = publicId, UserId = User.GetUserId() });
            return Ok(result);
        }
    }
}
