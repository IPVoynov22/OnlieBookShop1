using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineBookShop.Models;
using OnlineBookShop.Models.Dtos;
using OnlineBookShop.Services;

namespace OnlineBookShop.Controllers.Api
{
    /// <summary>
    /// REST API за вход/регистрация: /api/auth
    /// Върнатият токен се праща в хедъра: Authorization: Bearer {token}
    /// </summary>
    [ApiController]
    [Route("api/auth")]
    [Produces("application/json")]
    [AllowAnonymous]
    public class AuthApiController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthApiController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            var result = await _authService.RegisterAsync(model);
            if (!result.Success)
                return Conflict(new { error = result.Error });

            return StatusCode(StatusCodes.Status201Created, new { message = "Registration successful." });
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto dto)
        {
            var customer = await _authService.AuthenticateAsync(dto.Email, dto.Password);
            if (customer == null)
                return Unauthorized(new { error = "Invalid email or password." });

            var token = _authService.GenerateJwtToken(customer);
            return Ok(new AuthResponseDto(
                token,
                customer.Email,
                customer.Role ?? "User",
                $"{customer.FirstName} {customer.LastName}"));
        }
    }
}
