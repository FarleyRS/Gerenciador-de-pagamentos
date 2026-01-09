using Microsoft.AspNetCore.Mvc;
using PagamentosApi.Data;
using PagamentosApi.Models;
using PagamentosApi.Services;

namespace PagamentosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly AppDbContext _context;

        public AuthController(AuthService authService, AppDbContext context)
        {
            _authService = authService;
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest login)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == login.Email);
            if (user == null) return Unauthorized("Usuário não encontrado.");

            var (accessToken, refreshToken) = _authService.GenerateTokens(user);
            return Ok(new { accessToken, refreshToken });
        }

        [HttpPost("refresh")]
        public IActionResult Refresh([FromBody] RefreshTokenRequest request)
        {
            var user = _authService.ValidateRefreshToken(request.RefreshToken);
            if (user == null) return Unauthorized("Refresh token inválido ou expirado.");

            var (newAccessToken, newRefreshToken) = _authService.GenerateTokens(user);

            return Ok(new
            {
                accessToken = newAccessToken,
                refreshToken = newRefreshToken
            });
        }
    }

    public class LoginRequest
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }

    public class RefreshTokenRequest
    {
        public required string RefreshToken { get; set; }
    }
}
