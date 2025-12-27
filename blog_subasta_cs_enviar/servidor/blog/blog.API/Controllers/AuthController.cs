using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Port.In;
using Microsoft.AspNetCore.Mvc;

namespace blog.API.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthUseCase _authUseCase;

    public AuthController(IAuthUseCase authUseCase)
    {
        _authUseCase = authUseCase;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var response = await _authUseCase.LoginAsync(request);
        return Ok(response);
    }
}
