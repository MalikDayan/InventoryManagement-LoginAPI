using InventoryLoggingAPI.Data;
using InventoryLoggingAPI.DTOs;
using InventoryLoggingAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace InventoryLoggingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext dbContext, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            var existingUser = await _dbContext.Users
                .FirstOrDefaultAsync(x => x.UserName == request.UserName || x.Email == request.Email);

            if (existingUser != null)
            {
                return BadRequest(new
                {
                    code = "400",
                    message = "Username or email already exists",
                    data = (object?)null
                });
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User
            {
                FullName = request.FullName,
                UserName = request.UserName,
                Email = request.Email,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                code = "200",
                message = "User registered successfully",
                data = new
                {
                    user.Id,
                    user.FullName,
                    user.UserName,
                    user.Email,
                    user.CreatedAt
                }
            });
        }
        [AllowAnonymous]

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            var user = await _dbContext.Users
                .FirstOrDefaultAsync(x =>
                    x.UserName == request.UserNameOrEmail ||
                    x.Email == request.UserNameOrEmail);

            if (user == null)
            {
                return Unauthorized(new
                {
                    code = "401",
                    message = "Invalid username/email or password",
                    data = (object?)null
                });
            }

            var isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

            if (!isPasswordValid)
            {
                return Unauthorized(new
                {
                    code = "401",
                    message = "Invalid username/email or password",
                    data = (object?)null
                });
            }

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                code = "200",
                message = "Login successful",
                data = new
                {
                    token,
                    user = new
                    {
                        user.Id,
                        user.FullName,
                        user.UserName,
                        user.Email
                    }
                }
            });
        }

        private string GenerateJwtToken(User user)
        {
            var jwtKey = _configuration["Jwt:Key"];
            var jwtIssuer = _configuration["Jwt:Issuer"];
            var jwtAudience = _configuration["Jwt:Audience"];
            var expiryMinutes = Convert.ToDouble(_configuration["Jwt:ExpiryMinutes"]);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim("FullName", user.FullName),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey!));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}   