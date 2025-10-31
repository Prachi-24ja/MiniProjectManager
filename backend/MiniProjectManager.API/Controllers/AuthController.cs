using Microsoft.AspNetCore.Mvc;
using MiniProjectManager.API.DTOs;
using MiniProjectManager.API.Services;

namespace MiniProjectManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _users;
        private readonly ITokenService _tokens;
        public AuthController(IUserService users, ITokenService tokens) { _users = users; _tokens = tokens; }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var existing = await _users.GetByEmailAsync(dto.Email);
            if (existing != null) return Conflict(new { message = "Email already in use" });
            var user = await _users.CreateUserAsync(dto);
            var token = _tokens.CreateToken(user);
            return Ok(token);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var user = await _users.AuthenticateAsync(dto.Email, dto.Password);
            if (user == null) return Unauthorized(new { message = "Invalid credentials" });
            var token = _tokens.CreateToken(user);
            return Ok(token);
        }
    }
}
