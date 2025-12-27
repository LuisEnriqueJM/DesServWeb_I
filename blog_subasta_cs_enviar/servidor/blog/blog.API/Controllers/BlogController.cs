using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Port.In;
using Microsoft.AspNetCore.Mvc;

namespace blog.API.Controllers;

[ApiController]
[Route("blogs")]
public class BlogController : ControllerBase
{
    private readonly IBlogUseCase _blogUseCase;

    public BlogController(IBlogUseCase blogUseCase)
    {
        _blogUseCase = blogUseCase;
    }

    [HttpPost]
    public async Task<ActionResult<BlogResponse>> CreateBlog([FromBody] BlogRequest request)
    {
        var response = await _blogUseCase.CreateBlogAsync(request);
        return Created($"/blogs/{response.Id}", response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BlogResponse>> UpdateBlog(int id, [FromBody] BlogRequest request)
    {
        var response = await _blogUseCase.UpdateBlogAsync(id, request);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BlogResponse>> GetBlogById(int id)
    {
        var response = await _blogUseCase.GetBlogByIdAsync(id);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BlogResponse>>> GetAllBlogs()
    {
        var responses = await _blogUseCase.GetAllBlogsAsync();
        return Ok(responses);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<BlogResponse>>> GetAllActiveBlogs()
    {
        var responses = await _blogUseCase.GetAllActiveBlogsAsync();
        return Ok(responses);
    }

    [HttpGet("search")]
    public async Task<ActionResult<object>> SearchBlogs(
        [FromQuery] string searchTerm = "",
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sortBy = "id",
        [FromQuery] string sortDir = "ASC")
    {
        var all = (await _blogUseCase.GetAllBlogsAsync()).ToList();

        // Filtrar por término de búsqueda
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            all = all.Where(b =>
                (b.Titulo?.ToLower().Contains(term) ?? false) ||
                (b.Contenido?.ToLower().Contains(term) ?? false) ||
                (b.Usuario?.Nombre?.ToLower().Contains(term) ?? false) ||
                (b.Categoria?.Nombre?.ToLower().Contains(term) ?? false)
            ).ToList();
        }

        // Simple sorting by property name on BlogResponse
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            try
            {
                var prop = typeof(BlogResponse).GetProperty(sortBy, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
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
    public async Task<ActionResult<object>> GetAllBlogsPaginated(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sortBy = "id",
        [FromQuery] string sortDir = "ASC")
    {
        var all = (await _blogUseCase.GetAllBlogsAsync()).ToList();

        // Simple sorting by property name on BlogResponse
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            try
            {
                var prop = typeof(BlogResponse).GetProperty(sortBy, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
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
    public async Task<IActionResult> DeleteBlog(int id)
    {
        await _blogUseCase.DeleteBlogAsync(id);
        return NoContent();
    }

    [HttpPut("{id}/activate")]
    public async Task<ActionResult<BlogResponse>> ActivateBlog(int id)
    {
        var response = await _blogUseCase.ActivateBlogAsync(id);
        return Ok(response);
    }
}
