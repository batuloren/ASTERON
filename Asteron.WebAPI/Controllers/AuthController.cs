
using Asteron.Business.Abstract.Auth;
using Asteron.Shared.DTOs.AuthDTOs;
using Asteron.Shared.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Asteron.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);

            if (!result.IsSuccess)
                return Unauthorized(result);

            return Ok(result);
        }

        [Authorize]
        [HttpGet("Me")]
        public IActionResult Me()
        {
            var userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var fullName = User.FindFirst(
                System.Security.Claims.ClaimTypes.Name)?.Value;

            var email = User.FindFirst(
                System.Security.Claims.ClaimTypes.Email)?.Value;

            return Ok(new
            {
                UserId = userId,
                FullName = fullName,
                Email = email
            });
        }
    }
}
