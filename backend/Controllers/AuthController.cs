using backend.Auth;
using backend.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

// Вход: POST /api/auth/login → 200 с JWT или 401.
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        var token = _auth.Login(dto.Login, dto.Password);
        if (token is null)
        {
            return Unauthorized(new { message = "Неверный логин или пароль" }); // 401
        }
        return Ok(new { token, tokenType = "Bearer" });
    }
}
