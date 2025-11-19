using Microsoft.AspNetCore.Mvc;
using ProfileManagementAPI.Models;
using ProfileManagementAPI.Services;

namespace ProfileManagementAPI.Controllers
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

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            var (success, message) = await _authService.Register(user);

            if (!success)
                return BadRequest(new { error = message });

            return Ok(new { message = message });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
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