using Microsoft.AspNetCore.Mvc;
using VP_lab_11_MVP_WEB_API.Data;
using VP_lab_11_MVP_WEB_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace VP_lab_11_MVP_WEB_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            var user = _context.Users.FirstOrDefault(
                u => u.Username == request.Username);

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid credentials"
                });
            }

            var hasher = new PasswordHasher<User>();

            var result = hasher.VerifyHashedPassword(
                user, user.Password, request.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new
                {
                    message = "Invalid credentials"
                });
            }

            return Ok(new
            {
                message = "Login successful"
            });
        }

        
        [HttpPost("register")]
        public IActionResult Register(LoginRequest request)
        {
            if (_context.Users.Any(
                u => u.Username == request.Username))
            {
                return BadRequest(new
                {
                    message = "User already exists"
                });
            }

            var user = new User
            {
                Username = request.Username
            };

            var hasher = new PasswordHasher<User>();

            user.Password = hasher.HashPassword(
                user, request.Password);

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Registration successful"
            });
        }
    }

   
    public class LoginRequest
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}