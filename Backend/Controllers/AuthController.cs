using Microsoft.AspNetCore.Mvc;
using Backend.Data;
using Backend.Models;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var admin = _context.Admins.FirstOrDefault(a => a.Username == request.Username);
            
            if (admin == null || admin.PasswordHash != request.Password)
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }

            // In production, generate JWT here. For demo, we return a simple success flag.
            return Ok(new 
            { 
                message = "Login successful", 
                token = "fake-jwt-token-for-demo",
                user = admin.Username
            });
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
