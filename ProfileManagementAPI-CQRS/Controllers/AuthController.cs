using Microsoft.AspNetCore.Mvc;
using ProfileManagementAPI_CQRS.Models;
using ProfileManagementAPI_CQRS.Services;

namespace ProfileManagementAPI_CQRS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        // REGISTER
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (request == null)
                return BadRequest(new { error = "Invalid request" });

            var (success, message) = await _authService.Register(request);

            if (!success)
                return BadRequest(new { error = message });

            return Ok(new { message });
        }

        // LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (request == null)
                return BadRequest(new { error = "Invalid request" });

            var (success, response) = await _authService.Login(request.EmailOrUsername, request.Password);

            if (!success)
                return Unauthorized(response);

            return Ok(response);
        }
    }

    public class LoginRequest
    {
        public string EmailOrUsername { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
