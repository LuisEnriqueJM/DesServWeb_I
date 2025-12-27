using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Port.In;
using Microsoft.AspNetCore.Mvc;

namespace blog.API.Controllers;

[ApiController]
[Route("roles")]
public class RolController : ControllerBase
{
    private readonly IRolUseCase _rolUseCase;

    public RolController(IRolUseCase rolUseCase)
    {
        _rolUseCase = rolUseCase;
    }

    [HttpPost]
    public async Task<ActionResult<RolResponse>> CreateRol([FromBody] RolRequest request)
    {
        var response = await _rolUseCase.CreateRolAsync(request);
        return Created($"/roles/{response.Id}", response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<RolResponse>> UpdateRol(int id, [FromBody] RolRequest request)
    {
        var response = await _rolUseCase.UpdateRolAsync(id, request);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RolResponse>> GetRolById(int id)
    {
        var response = await _rolUseCase.GetRolByIdAsync(id);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RolResponse>>> GetAllRoles()
    {
        var responses = await _rolUseCase.GetAllRolesAsync();
        return Ok(responses);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<RolResponse>>> GetAllActiveRoles()
    {
        var responses = await _rolUseCase.GetAllActiveRolesAsync();
        return Ok(responses);
    }

    [HttpGet("search")]
    public async Task<ActionResult<object>> SearchRoles(
        [FromQuery] string searchTerm = "",
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sortBy = "id",
        [FromQuery] string sortDir = "ASC")
    {
        var all = (await _rolUseCase.GetAllRolesAsync()).ToList();

        // Filtrar por término de búsqueda
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            all = all.Where(r =>
                (r.Nombre?.ToLower().Contains(term) ?? false) ||
                (r.Descripcion?.ToLower().Contains(term) ?? false)
            ).ToList();
        }

        // Simple sorting by property name on RolResponse
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            try
            {
                var prop = typeof(RolResponse).GetProperty(sortBy, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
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
    public async Task<ActionResult<object>> GetAllRolesPaginated(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sortBy = "id",
        [FromQuery] string sortDir = "ASC")
    {
        var all = (await _rolUseCase.GetAllRolesAsync()).ToList();

        // Simple sorting by property name on RolResponse
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            try
            {
                var prop = typeof(RolResponse).GetProperty(sortBy, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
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
    public async Task<IActionResult> DeleteRol(int id)
    {
        await _rolUseCase.DeleteRolAsync(id);
        return NoContent();
    }
}
