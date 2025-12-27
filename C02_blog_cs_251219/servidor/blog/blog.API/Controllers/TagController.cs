using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Port.In;
using Microsoft.AspNetCore.Mvc;

namespace blog.API.Controllers;

[ApiController]
[Route("tags")]
public class TagController : ControllerBase
{
    private readonly ITagUseCase _tagUseCase;

    public TagController(ITagUseCase tagUseCase)
    {
        _tagUseCase = tagUseCase;
    }

    [HttpPost]
    public async Task<ActionResult<TagResponse>> CreateTag([FromBody] TagRequest request)
    {
        var response = await _tagUseCase.CreateTagAsync(request);
        return Created($"/tags/{response.Id}", response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TagResponse>> UpdateTag(int id, [FromBody] TagRequest request)
    {
        var response = await _tagUseCase.UpdateTagAsync(id, request);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TagResponse>> GetTagById(int id)
    {
        var response = await _tagUseCase.GetTagByIdAsync(id);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TagResponse>>> GetAllTags()
    {
        var responses = await _tagUseCase.GetAllTagsAsync();
        return Ok(responses);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<TagResponse>>> GetAllActiveTags()
    {
        var responses = await _tagUseCase.GetAllActiveTagsAsync();
        return Ok(responses);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTag(int id)
    {
        await _tagUseCase.DeleteTagAsync(id);
        return NoContent();
    }
}
