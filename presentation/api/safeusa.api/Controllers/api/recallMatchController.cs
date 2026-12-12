using MediatR;
using Microsoft.AspNetCore.Mvc;
using safeusa.api.Extensions;
using safeusa.application.DTO;
using safeusa.application.Feature.recallMatchFeature.request.Commands;
using safeusa.application.Feature.recallMatchFeature.request.Queries;
using safeusa.domain.enums;

namespace safeusa.api.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class recallMatchController : ControllerBase
    {
        private readonly IMediator _mediator;

        public recallMatchController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET api/recallMatch?status=Open → recalls affecting my items
        [HttpGet]
        public async Task<IActionResult> getMyMatches([FromQuery] MatchStatus? status)
        {
            var result = await _mediator.Send(new getMyRecallMatchesRequest { UserId = User.GetUserId(), Status = status });
            return Ok(result);
        }

        // GET api/recallMatch/{publicId} → details; marks it as seen
        [HttpGet("{publicId:guid}")]
        public async Task<IActionResult> getMatch(Guid publicId)
        {
            var result = await _mediator.Send(new getMyRecallMatchRequest { PublicId = publicId, UserId = User.GetUserId() });
            return Ok(result);
        }

        // POST api/recallMatch/{publicId}/resolve → "I fixed it" / "Not my item"
        [HttpPost("{publicId:guid}/resolve")]
        public async Task<IActionResult> resolve(Guid publicId, [FromBody] resolveRecallMatchDTO resolveDTO)
        {
            var result = await _mediator.Send(new resolveRecallMatchCommand
            {
                PublicId = publicId,
                UserId = User.GetUserId(),
                resolveDTO = resolveDTO
            });
            return Ok(result);
        }

        // POST api/recallMatch/{publicId}/reopen → undo resolve
        [HttpPost("{publicId:guid}/reopen")]
        public async Task<IActionResult> reopen(Guid publicId)
        {
            var result = await _mediator.Send(new reopenRecallMatchCommand { PublicId = publicId, UserId = User.GetUserId() });
            return Ok(result);
        }

        // POST api/recallMatch/{publicId}/remind → "Remind me later"
        [HttpPost("{publicId:guid}/remind")]
        public async Task<IActionResult> remind(Guid publicId, [FromBody] remindRecallMatchDTO remindDTO)
        {
            var result = await _mediator.Send(new remindRecallMatchCommand
            {
                PublicId = publicId,
                UserId = User.GetUserId(),
                remindDTO = remindDTO
            });
            return Ok(result);
        }
    }
}
