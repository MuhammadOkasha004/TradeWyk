using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Tradewyk.Domain.Entities;
using Tradewyk.Domain.Rules;
using Tradewyk.Infrastructure.Repositories;

namespace Tradewyk.Client.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserRepository _userRepo;
        private readonly IConfiguration _config;

        public AuthController(UserRepository userRepo, IConfiguration config)
        {
            _userRepo = userRepo;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);

                if (user.Role != UserRoles.Seller && user.Role != UserRoles.Buyer)
                    return BadRequest(new { message = "Role must be Seller or Buyer" });

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
                user.CreatedAt = DateTime.UtcNow;

                var createdUser = await _userRepo.RegisterAsync(user);
                var token = GenerateJwtToken(createdUser);

                return Ok(new { token, userId = createdUser.Id, email = createdUser.Email, role = createdUser.Role });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[AUTH API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[AUTH API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[AUTH API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred during registration.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User login)
        {
            try
            {
                if (string.IsNullOrEmpty(login.Email) || string.IsNullOrEmpty(login.PasswordHash))
                    return BadRequest(new { message = "Email and password are required" });

                var user = await _userRepo.GetByEmailAsync(login.Email);
                if (user == null || !BCrypt.Net.BCrypt.Verify(login.PasswordHash, user.PasswordHash))
                    return Unauthorized(new { message = "Invalid credentials" });

                if (user.IsSuspended)
                    return Unauthorized(new { message = "Account is suspended" });

                var token = GenerateJwtToken(user);
                return Ok(new { token, userId = user.Id, email = user.Email, role = user.Role, fullName = user.FullName });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[AUTH API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[AUTH API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[AUTH API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred during login.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok(new { message = "Logged out successfully" });
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
                ?? _config["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT_SECRET not configured");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var expireHours = int.Parse(_config["Jwt:ExpireHours"] ?? "24");
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"] ?? "Tradewyk",
                audience: _config["Jwt:Audience"] ?? "Tradewyk",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(expireHours),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
