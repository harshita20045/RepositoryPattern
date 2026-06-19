
using Microsoft.AspNetCore.Mvc;
using RepositoryPattern.Application.Interfaces.Services;

using RepositoryPattern.Application.DTOs;
namespace RepositoryPattern.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var token = await _auth.Register(request.Username, request.Password);
        return Ok(token);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var token = await _auth.Login(request.Username, request.Password);
        return Ok(token);
    }

    [HttpGet("secure")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public IActionResult Secure()
    {
        return Ok("Authorized!");
    }
}