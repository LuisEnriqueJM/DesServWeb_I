using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Port.In;
using Microsoft.AspNetCore.Mvc;

namespace blog.API.Controllers;

[ApiController]
[Route("comentarios")]
public class ComentarioController : ControllerBase
{
    private readonly IComentarioUseCase _comentarioUseCase;

    public ComentarioController(IComentarioUseCase comentarioUseCase)
    {
        _comentarioUseCase = comentarioUseCase;
    }

    [HttpPost]
    public async Task<ActionResult<ComentarioResponse>> CreateComentario([FromBody] ComentarioRequest request)
    {
        var response = await _comentarioUseCase.CreateComentarioAsync(request);
        return Created($"/comentarios/{response.Id}", response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ComentarioResponse>> UpdateComentario(int id, [FromBody] ComentarioRequest request)
    {
        var response = await _comentarioUseCase.UpdateComentarioAsync(id, request);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ComentarioResponse>> GetComentarioById(int id)
    {
        var response = await _comentarioUseCase.GetComentarioByIdAsync(id);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ComentarioResponse>>> GetAllComentarios()
    {
        var responses = await _comentarioUseCase.GetAllComentariosAsync();
        return Ok(responses);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<ComentarioResponse>>> GetAllActiveComentarios()
    {
        var responses = await _comentarioUseCase.GetAllActiveComentariosAsync();
        return Ok(responses);
    }

    [HttpGet("search")]
    public async Task<ActionResult<object>> SearchComentarios(
        [FromQuery] string searchTerm = "",
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sortBy = "id",
        [FromQuery] string sortDir = "ASC")
    {
        var all = (await _comentarioUseCase.GetAllComentariosAsync()).ToList();

        // Filtrar por término de búsqueda
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            all = all.Where(c =>
                (c.Contenido?.ToLower().Contains(term) ?? false) ||
                (c.Usuario?.Nombre?.ToLower().Contains(term) ?? false) ||
                (c.Blog?.Titulo?.ToLower().Contains(term) ?? false)
            ).ToList();
        }

        // Simple sorting by property name on ComentarioResponse
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            try
            {
                var prop = typeof(ComentarioResponse).GetProperty(sortBy, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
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
    public async Task<ActionResult<object>> GetAllComentariosPaginated(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sortBy = "id",
        [FromQuery] string sortDir = "ASC")
    {
        var all = (await _comentarioUseCase.GetAllComentariosAsync()).ToList();

        // Simple sorting by property name on ComentarioResponse
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            try
            {
                var prop = typeof(ComentarioResponse).GetProperty(sortBy, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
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

    [HttpGet("blog/{blogId}")]
    public async Task<ActionResult<IEnumerable<ComentarioResponse>>> GetComentariosByBlogId(int blogId)
    {
        var responses = await _comentarioUseCase.GetComentariosByBlogIdAsync(blogId);
        return Ok(responses);
    }

    [HttpGet("usuario/{usuarioId}")]
    public async Task<ActionResult<IEnumerable<ComentarioResponse>>> GetComentariosByUsuarioId(int usuarioId)
    {
        var responses = await _comentarioUseCase.GetComentariosByUsuarioIdAsync(usuarioId);
        return Ok(responses);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteComentario(int id)
    {
        await _comentarioUseCase.DeleteComentarioAsync(id);
        return NoContent();
    }
}
