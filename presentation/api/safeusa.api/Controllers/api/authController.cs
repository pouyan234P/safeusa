using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using safeusa.api.Extensions;
using safeusa.application.DTO;
using safeusa.application.Feature.authFeature.request.Commands;
using safeusa.application.Feature.authFeature.request.Queries;

namespace safeusa.api.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class authController : ControllerBase
    {
        private readonly IMediator _mediator;

        public authController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // POST api/auth/register → creates a Customer and returns a token (already logged in)
        [HttpPost("register")]
        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> register([FromBody] registerDTO registerDTO)
        {
            var result = await _mediator.Send(new registerCommand { registerDTO = registerDTO });
            return result.Success ? Ok(result) : BadRequest(new { errors = result.Errors });
        }

        // POST api/auth/login → token
        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> login([FromBody] userForLogingDTO loginDTO)
        {
            var result = await _mediator.Send(new loginCommand { loginDTO = loginDTO });
            return result.Success ? Ok(result) : Unauthorized(new { errors = result.Errors });
        }

        // GET api/auth/me → my profile and roles
        [HttpGet("me")]
        public async Task<IActionResult> me()
        {
            return Ok(await _mediator.Send(new getMeRequest { UserId = User.GetUserId() }));
        }

        // PUT api/auth/me → edit my name, family, country, phone
        [HttpPut("me")]
        public async Task<IActionResult> updateMe([FromBody] updateUserDTO userDTO)
        {
            return Ok(await _mediator.Send(new updateMyProfileCommand { UserId = User.GetUserId(), userDTO = userDTO }));
        }

        // POST api/auth/change-password
        [HttpPost("change-password")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> changePassword([FromBody] changePasswordDTO passwordDTO)
        {
            var result = await _mediator.Send(new changePasswordCommand { UserId = User.GetUserId(), passwordDTO = passwordDTO });
            return result.Success ? Ok(result) : BadRequest(new { errors = result.Errors });
        }

        // POST api/auth/assign-role → admin only, e.g. { "userId": 5, "roleName": "Admin" }
        [HttpPost("assign-role")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<IActionResult> assignRole([FromBody] assignRoleDTO roleDTO)
        {
            return Ok(await _mediator.Send(new assignRoleCommand { roleDTO = roleDTO }));
        }
    }
}
