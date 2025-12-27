using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Port.In;
using Microsoft.AspNetCore.Mvc;

namespace blog.API.Controllers;

[ApiController]
[Route("usuarios")]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioUseCase _usuarioUseCase;

    public UsuarioController(IUsuarioUseCase usuarioUseCase)
    {
        _usuarioUseCase = usuarioUseCase;
    }

    [HttpPost]
    public async Task<ActionResult<UsuarioResponse>> CreateUsuario([FromBody] UsuarioRequest request)
    {
        var response = await _usuarioUseCase.CreateUsuarioAsync(request);
        return Created($"/usuarios/{response.Id}", response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UsuarioResponse>> UpdateUsuario(int id, [FromBody] UsuarioUpdateRequest request)
    {
        var response = await _usuarioUseCase.UpdateUsuarioAsync(id, request);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UsuarioResponse>> GetUsuarioById(int id)
    {
        var response = await _usuarioUseCase.GetUsuarioByIdAsync(id);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UsuarioResponse>>> GetAllUsuarios()
    {
        var responses = await _usuarioUseCase.GetAllUsuariosAsync();
        return Ok(responses);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<UsuarioResponse>>> GetAllActiveUsuarios()
    {
        var responses = await _usuarioUseCase.GetAllActiveUsuariosAsync();
        return Ok(responses);
    }

    [HttpGet("search")]
    public async Task<ActionResult<object>> SearchUsuarios(
        [FromQuery] string searchTerm = "",
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sortBy = "id",
        [FromQuery] string sortDir = "ASC")
    {
        var all = (await _usuarioUseCase.GetAllUsuariosAsync()).ToList();

        // Filtrar por término de búsqueda
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            all = all.Where(u =>
                (u.Nombre?.ToLower().Contains(term) ?? false) ||
                (u.Login?.ToLower().Contains(term) ?? false) ||
                (u.Email?.ToLower().Contains(term) ?? false) ||
                (u.Documento?.ToLower().Contains(term) ?? false) ||
                (u.DocumentoNumero?.ToLower().Contains(term) ?? false)
            ).ToList();
        }

        // Simple sorting by property name on UsuarioResponse
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            try
            {
                var prop = typeof(UsuarioResponse).GetProperty(sortBy, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (prop != null)
                {
                    all = (sortDir?.ToUpper() == "DESC")
                        ? all.OrderByDescending(x => prop.GetValue(x, null)).ToList()
                        : all.OrderBy(x => prop.GetValue(x, null)).ToList();
                }
            }
            catch
            {
                // Ignore sorting errors and continue
            }
        }

        var totalElements = all.Count;
        var totalPages = size > 0 ? (int)Math.Ceiling(totalElements / (double)size) : 1;
        var skip = page * size;
        var pageContent = size > 0 ? all.Skip(skip).Take(size).ToList() : all;

        var result = new
        {
            content = pageContent,
            pageable = new
            {
                sort = new { empty = false, sorted = true, unsorted = false },
                offset = skip,
                pageNumber = page,
                pageSize = size,
                paged = true,
                unpaged = false
            },
            totalPages = totalPages,
            totalElements = totalElements,
            last = page >= totalPages - 1,
            size = size,
            number = page,
            first = page == 0,
            numberOfElements = pageContent.Count,
            empty = pageContent.Count == 0
        };

        return Ok(result);
    }

    [HttpGet("paginated")]
    public async Task<ActionResult<object>> GetAllUsuariosPaginated(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sortBy = "id",
        [FromQuery] string sortDir = "ASC")
    {
        var all = (await _usuarioUseCase.GetAllUsuariosAsync()).ToList();

        // Simple sorting by property name on UsuarioResponse
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            try
            {
                var prop = typeof(UsuarioResponse).GetProperty(sortBy, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (prop != null)
                {
                    all = (sortDir?.ToUpper() == "DESC")
                        ? all.OrderByDescending(x => prop.GetValue(x, null)).ToList()
                        : all.OrderBy(x => prop.GetValue(x, null)).ToList();
                }
            }
            catch
            {
                // Ignore sorting errors and continue
            }
        }

        var totalElements = all.Count;
        var totalPages = size > 0 ? (int)Math.Ceiling(totalElements / (double)size) : 1;
        var skip = page * size;
        var pageContent = size > 0 ? all.Skip(skip).Take(size).ToList() : all;

        var result = new
        {
            content = pageContent,
            pageable = new
            {
                sort = new { empty = false, sorted = true, unsorted = false },
                offset = skip,
                pageNumber = page,
                pageSize = size,
                paged = true,
                unpaged = false
            },
            totalPages = totalPages,
            totalElements = totalElements,
            last = page >= totalPages - 1,
            size = size,
            number = page,
            first = page == 0,
            numberOfElements = pageContent.Count,
            empty = pageContent.Count == 0
        };

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUsuario(int id)
    {
        await _usuarioUseCase.DeleteUsuarioAsync(id);
        return NoContent();
    }
}
