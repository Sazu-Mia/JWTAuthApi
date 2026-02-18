using AuthApi.Data;
using AuthApi.DTOs;
using AuthApi.Models;
using AuthApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                if(!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _authService.RegisterAsync(request);
                if (request == null)
                    return Conflict(new { message = "Username or email already exists" });

                return Ok(new
                {
                    message = "User registered successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration");
                return StatusCode(500, new { message = "An error occurred during registration" });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _authService.LoginAsync(loginDto);

                if (result == null)
                    return Unauthorized(new { message = "Invalid username or password" });

                return Ok(new
                {
                    message = "Login successful",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                return StatusCode(500, new { message = "An error occurred during login" });
            }
        }

        // ************************************************************************************************

        // The codes are below also correct, for this no need service

        //*************************************************************************************************

        // Register
        //[HttpPost("register")]
        //public async Task<IActionResult> Register(RegisterRequest request)
        //{
        //    if (await _context.Users.AnyAsync(u => u.Username == request.Username))
        //        return BadRequest("User already exits!");

        //    var user = new User
        //    {
        //        Username = request.Username,
        //        Email = request.Email,
        //        PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        //    };

        //    _context.Users.Add(user);
        //    await _context.SaveChangesAsync();

        //    return Ok(user);
        //}

        ////Login

        //[HttpPost("login")]
        //public async Task<IActionResult> Login(LoginRequest request)
        //{
        //    var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
        //    if(user == null) return Unauthorized("Invalid Credentials");

        //    if(!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash)) return Unauthorized("Invalid Credentials");

        //    var token = GenerateJwtToken(user);
        //    return Ok(token);
        //}

        //private AuthResponse GenerateJwtToken(User user)
        //{
        //    var claims = new[]
        //    {
        //        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        //        new Claim(ClaimTypes.Name, user.Username),
        //        new Claim(ClaimTypes.Email, user.Email)
        //    };

        //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

        //    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        //    var expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Jwt:DurationInMinutes"]));

        //    var token = new JwtSecurityToken(
        //       _configuration["Jwt:Issuer"],
        //       _configuration["Jwt:Audience"],
        //       claims,
        //       expires: expires,
        //       signingCredentials: creds);

        //    return new AuthResponse
        //    {
        //        Token = new JwtSecurityTokenHandler().WriteToken(token),
        //        TokenExpiration = expires,
        //    };
        //}
    }
}
