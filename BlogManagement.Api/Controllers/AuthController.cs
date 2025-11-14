// File: Controllers/AuthController.cs
using System.Security.Claims;
using BlogManagement.Api.Models.Dtos.Auth;
using BlogManagement.Api.Providers.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthProvider _authProvider;

        public AuthController(IAuthProvider authProvider)
        {
            _authProvider = authProvider;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            var result = await _authProvider.LoginAsync(dto);
            if (result is null)
                return Unauthorized(new { message = "Invalid username or password." });

            return Ok(result);
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult Me()
        {
            var user = HttpContext.User;
            var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var username = user.FindFirstValue(ClaimTypes.Name);
            var role = user.FindFirstValue(ClaimTypes.Role);

            if (id is null || username is null || role is null)
                return Unauthorized();

            var dto = new CurrentUserDto
            {
                UserId = int.Parse(id),
                Username = username,
                Role = role
            };

            return Ok(dto);
        }
    }
}
