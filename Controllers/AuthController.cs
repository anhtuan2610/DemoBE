using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDemo1.DTOs;
using ProjectDemo1.Services.Interfaces;

namespace ProjectDemo1.Controllers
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

        [HttpPost("login")]
        public ActionResult<ApiResponse<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            var result = _authService.Login(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [Authorize]
        [HttpGet("profile")]
        public ActionResult<ApiResponse<object>> GetProfile()
        {
            // Lấy Username từ các Claims trong JWT Token
            var username = User.Identity?.Name;

            return Ok(ApiResponse<object>.Ok(new
            {
                Username = username,
                Roles = new[] { "Admin", "User" },
                LastLogin = DateTime.Now
            }, "Profile retrieved successfully"));
        }
    }
}
