using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Port.In;
using Microsoft.AspNetCore.Mvc;

namespace blog.API.Controllers;

[ApiController]
[Route("parametros")]
public class ParametroController : ControllerBase
{
    private readonly IParametroUseCase _parametroUseCase;

    public ParametroController(IParametroUseCase parametroUseCase)
    {
        _parametroUseCase = parametroUseCase;
    }

    [HttpPost]
    public async Task<ActionResult<ParametroResponse>> CreateParametro([FromBody] ParametroRequest request)
    {
        var response = await _parametroUseCase.CreateParametroAsync(request);
        return Created($"/parametros/{response.Id}", response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ParametroResponse>> UpdateParametro(int id, [FromBody] ParametroRequest request)
    {
        var response = await _parametroUseCase.UpdateParametroAsync(id, request);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ParametroResponse>> GetParametroById(int id)
    {
        var response = await _parametroUseCase.GetParametroByIdAsync(id);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ParametroResponse>>> GetAllParametros()
    {
        var responses = await _parametroUseCase.GetAllParametrosAsync();
        return Ok(responses);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<ParametroResponse>>> GetAllActiveParametros()
    {
        var responses = await _parametroUseCase.GetAllActiveParametrosAsync();
        return Ok(responses);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteParametro(int id)
    {
        await _parametroUseCase.DeleteParametroAsync(id);
        return NoContent();
    }
}
