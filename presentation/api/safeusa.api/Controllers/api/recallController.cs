using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using safeusa.application.DTO;
using safeusa.application.Feature.recallFeature.request.Commands;
using safeusa.application.Feature.recallFeature.request.Queries;
using safeusa.domain.enums;

namespace safeusa.api.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class recallController : ControllerBase
    {
        private readonly IMediator _mediator;

        public recallController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET api/recall?category=Vehicle&page=1&pageSize=20 → newest recalls (any logged-in user)
        [HttpGet]
        public async Task<IActionResult> getRecalls([FromQuery] RecallCategory? category,
            [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _mediator.Send(new getAllRecallRequest
            {
                Category = category,
                Page = page,
                PageSize = pageSize
            });
            return Ok(result);
        }

        // GET api/recall/lookup?make=toyota&model=camry&year=2021 → ask NHTSA live (nothing is saved)
        [HttpGet("lookup")]
        public async Task<IActionResult> lookup([FromQuery] string make, [FromQuery] string model, [FromQuery] int year)
        {
            if (string.IsNullOrWhiteSpace(make) || string.IsNullOrWhiteSpace(model) || year < 1950 || year > DateTime.UtcNow.Year + 1)
                return BadRequest(new { errors = new[] { "make, model and a valid year are required." } });

            var result = await _mediator.Send(new lookupVehicleRecallsRequest { Make = make, Model = model, Year = year });
            return Ok(result);
        }

        // POST api/recall/sync/nhtsa → admin: import NHTSA recalls for every car model our users own
        [HttpPost("sync/nhtsa")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<IActionResult> syncNhtsa()
        {
            var result = await _mediator.Send(new syncVehicleRecallsCommand());
            return Ok(result);
        }

        // GET api/recall/lookup/cpsc?upc=012345678905  (or ?model=NP-200, or ?productName=crib) → ask CPSC live
        [HttpGet("lookup/cpsc")]
        public async Task<IActionResult> lookupCpsc([FromQuery] string? upc, [FromQuery] string? model, [FromQuery] string? productName)
        {
            var result = await _mediator.Send(new lookupCpscRecallsRequest { Upc = upc, Model = model, ProductName = productName });
            return Ok(result);
        }

        // POST api/recall/sync/cpsc → admin: import CPSC recalls published in the last 7 days (365 the first time)
        [HttpPost("sync/cpsc")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<IActionResult> syncCpsc()
        {
            var result = await _mediator.Send(new syncCpscRecallsCommand());
            return Ok(result);
        }

        // GET api/recall/lookup/fda?text=peanut butter  (a brand, product or UPC) → ask openFDA live
        [HttpGet("lookup/fda")]
        public async Task<IActionResult> lookupFda([FromQuery] string? text)
        {
            var result = await _mediator.Send(new lookupFdaRecallsRequest { Text = text ?? "" });
            return Ok(result);
        }

        // POST api/recall/sync/fda → admin: import FDA food recalls from the last 14 days (365 the first time)
        [HttpPost("sync/fda")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<IActionResult> syncFda()
        {
            var result = await _mediator.Send(new syncFdaRecallsCommand());
            return Ok(result);
        }

        // GET api/recall/lookup/fda/drug?text=ibuprofen  (a medicine, brand, company or NDC) → ask openFDA live
        [HttpGet("lookup/fda/drug")]
        public async Task<IActionResult> lookupFdaDrug([FromQuery] string? text)
        {
            var result = await _mediator.Send(new lookupFdaDrugRecallsRequest { Text = text ?? "" });
            return Ok(result);
        }

        // POST api/recall/sync/fda/drug → admin: import FDA drug recalls from the last 14 days (365 the first time)
        [HttpPost("sync/fda/drug")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<IActionResult> syncFdaDrug()
        {
            var result = await _mediator.Send(new syncFdaDrugRecallsCommand());
            return Ok(result);
        }

        // GET api/recall/lookup/fda/device?text=insulin pump  (a device, company, model or catalog number) → ask openFDA live
        [HttpGet("lookup/fda/device")]
        public async Task<IActionResult> lookupFdaDevice([FromQuery] string? text)
        {
            var result = await _mediator.Send(new lookupFdaDeviceRecallsRequest { Text = text ?? "" });
            return Ok(result);
        }

        // POST api/recall/sync/fda/device → admin: import FDA medical device recalls from the last 14 days (365 the first time)
        [HttpPost("sync/fda/device")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<IActionResult> syncFdaDevice()
        {
            var result = await _mediator.Send(new syncFdaDeviceRecallsCommand());
            return Ok(result);
        }

        // GET api/recall/lookup/fsis?text=chicken sausage  (a brand, product, company or UPC) → ask USDA FSIS live
        [HttpGet("lookup/fsis")]
        public async Task<IActionResult> lookupFsis([FromQuery] string? text)
        {
            var result = await _mediator.Send(new lookupFsisRecallsRequest { Text = text ?? "" });
            return Ok(result);
        }

        // POST api/recall/sync/fsis → admin: import USDA meat / poultry recalls from the last 14 days (365 the first time)
        [HttpPost("sync/fsis")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<IActionResult> syncFsis()
        {
            var result = await _mediator.Send(new syncFsisRecallsCommand());
            return Ok(result);
        }

        // GET api/recall/lookup/nhtsa/campaign?number=24C001000 → ask NHTSA live for one campaign (car seat, tire, equipment, vehicle)
        [HttpGet("lookup/nhtsa/campaign")]
        public async Task<IActionResult> lookupNhtsaCampaign([FromQuery] string? number)
        {
            var result = await _mediator.Send(new lookupNhtsaCampaignRequest { Number = number ?? "" });
            return Ok(result);
        }

        // POST api/recall/sync/nhtsa/equipment → admin: import NHTSA tire, car seat and vehicle equipment recalls (10 years back the first time)
        [HttpPost("sync/nhtsa/equipment")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<IActionResult> syncNhtsaEquipment()
        {
            var result = await _mediator.Send(new syncNhtsaEquipmentRecallsCommand());
            return Ok(result);
        }

        // GET api/recall/{publicId}
        [HttpGet("{publicId:guid}")]
        public async Task<IActionResult> getRecall(Guid publicId)
        {
            var result = await _mediator.Send(new getRecallRequest { PublicId = publicId });
            return Ok(result);
        }

        // POST api/recall → admin adds a recall with its products; matching runs right away
        [HttpPost]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<IActionResult> addRecall([FromBody] setRecallDTO recallDTO)
        {
            var result = await _mediator.Send(new createRecallCommand { recallDTO = recallDTO });
            return CreatedAtAction(nameof(getRecall), new { publicId = result.publicId }, result);
        }

        // POST api/recall/{publicId}/match → admin: check this recall against all items again
        [HttpPost("{publicId:guid}/match")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<IActionResult> runMatching(Guid publicId)
        {
            var result = await _mediator.Send(new runRecallMatchingCommand { PublicId = publicId });
            return Ok(result);
        }
    }
}
