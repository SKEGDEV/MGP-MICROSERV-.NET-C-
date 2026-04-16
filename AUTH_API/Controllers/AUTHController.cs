using AUTH_API.CORE.DTOs.Request;
using AUTH_API.CORE.Interfaces.Application;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace AUTH_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] SignupRequestDTO request)
        {
            await _authService.CreateAccountAsync(request);
            return Ok(new { Message = "User registered successfully." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] SigningRequestDTO request)
        {
            var tokens = await _authService.LoginAsync(request);
            return Ok(tokens);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDTO request)
        {
            var tokens = await _authService.RefreshTokenAsync(request);
            return Ok(tokens);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenRequestDTO request)
        {
            var handler = new JwtSecurityTokenHandler();
            if (handler.CanReadToken(request.token))
            {
                var jwtToken = handler.ReadJwtToken(request.token);
                var sessionClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "sessionId")?.Value;
                if (!string.IsNullOrEmpty(sessionClaim) && Guid.TryParse(sessionClaim, out var sessionUid))
                {
                    await _authService.LogoutAsync(sessionUid);
                }
            }
            return Ok(new { Message = "Logged out successfully." });
        }

        [HttpPost("validate-session")]
        public async Task<IActionResult> ValidateSession()
        {
            string authHeader = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                return Unauthorized(new { Message = "Missing or invalid Authorization header." });
            }

            var token = authHeader.Substring("Bearer ".Length).Trim();
            var result = await _authService.ValidateSessionAsync(token);
            
            return Ok(result);
        }
    }
}
