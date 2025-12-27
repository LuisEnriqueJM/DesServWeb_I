using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Port.In;
using Microsoft.AspNetCore.Mvc;

namespace blog.API.Controllers;

[ApiController]
[Route("categorias")]
public class CategoriaController : ControllerBase
{
    private readonly ICategoriaUseCase _categoriaUseCase;

    public CategoriaController(ICategoriaUseCase categoriaUseCase)
    {
        _categoriaUseCase = categoriaUseCase;
    }

    [HttpPost]
    public async Task<ActionResult<CategoriaResponse>> CreateCategoria([FromBody] CategoriaRequest request)
    {
        var response = await _categoriaUseCase.CreateCategoriaAsync(request);
        return Created($"/categorias/{response.Id}", response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CategoriaResponse>> UpdateCategoria(int id, [FromBody] CategoriaRequest request)
    {
        var response = await _categoriaUseCase.UpdateCategoriaAsync(id, request);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoriaResponse>> GetCategoriaById(int id)
    {
        var response = await _categoriaUseCase.GetCategoriaByIdAsync(id);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaResponse>>> GetAllCategorias()
    {
        var responses = await _categoriaUseCase.GetAllCategoriasAsync();
        return Ok(responses);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<CategoriaResponse>>> GetAllActiveCategorias()
    {
        var responses = await _categoriaUseCase.GetAllActiveCategoriasAsync();
        return Ok(responses);
    }

    [HttpGet("search")]
    public async Task<ActionResult<object>> SearchCategorias(
        [FromQuery] string searchTerm = "",
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sortBy = "id",
        [FromQuery] string sortDir = "ASC")
    {
        var all = (await _categoriaUseCase.GetAllCategoriasAsync()).ToList();

        // Filtrar por término de búsqueda
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            all = all.Where(c =>
                (c.Nombre?.ToLower().Contains(term) ?? false) ||
                (c.Descripcion?.ToLower().Contains(term) ?? false)
            ).ToList();
        }

        // Simple sorting by property name on CategoriaResponse
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            try
            {
                var prop = typeof(CategoriaResponse).GetProperty(sortBy, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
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
    public async Task<ActionResult<object>> GetAllCategoriasPaginated(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sortBy = "id",
        [FromQuery] string sortDir = "ASC")
    {
        var all = (await _categoriaUseCase.GetAllCategoriasAsync()).ToList();

        // Simple sorting by property name on CategoriaResponse
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            try
            {
                var prop = typeof(CategoriaResponse).GetProperty(sortBy, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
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
    public async Task<IActionResult> DeleteCategoria(int id)
    {
        await _categoriaUseCase.DeleteCategoriaAsync(id);
        return NoContent();
    }
}
