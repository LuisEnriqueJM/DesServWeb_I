using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Port.In;
using Microsoft.AspNetCore.Mvc;

namespace blog.API.Controllers;

[ApiController]
[Route("likes")]
public class LikeController : ControllerBase
{
    private readonly ILikeUseCase _likeUseCase;

    public LikeController(ILikeUseCase likeUseCase)
    {
        _likeUseCase = likeUseCase;
    }

    [HttpPost]
    public async Task<ActionResult<LikeResponse>> CreateLike([FromBody] LikeRequest request)
    {
        var response = await _likeUseCase.CreateLikeAsync(request);
        return Created($"/likes/{response.Id}", response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<LikeResponse>> UpdateLike(int id, [FromBody] LikeRequest request)
    {
        var response = await _likeUseCase.UpdateLikeAsync(id, request);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LikeResponse>> GetLikeById(int id)
    {
        var response = await _likeUseCase.GetLikeByIdAsync(id);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LikeResponse>>> GetAllLikes()
    {
        var responses = await _likeUseCase.GetAllLikesAsync();
        return Ok(responses);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<LikeResponse>>> GetAllActiveLikes()
    {
        var responses = await _likeUseCase.GetAllActiveLikesAsync();
        return Ok(responses);
    }

    [HttpPost("toggle")]
    public async Task<ActionResult<LikeResponse>> ToggleLike([FromBody] LikeRequest request)
    {
        var response = await _likeUseCase.ToggleLikeAsync(request);
        return Ok(response);
    }

    [HttpGet("blog/{blogId}")]
    public async Task<ActionResult<IEnumerable<LikeResponse>>> GetLikesByBlogId(int blogId)
    {
        var responses = await _likeUseCase.GetLikesByBlogIdAsync(blogId);
        return Ok(responses);
    }

    [HttpGet("comentario/{comentarioId}")]
    public async Task<ActionResult<IEnumerable<LikeResponse>>> GetLikesByComentarioId(int comentarioId)
    {
        var responses = await _likeUseCase.GetLikesByComentarioIdAsync(comentarioId);
        return Ok(responses);
    }

    [HttpGet("usuario/{usuarioId}")]
    public async Task<ActionResult<IEnumerable<LikeResponse>>> GetLikesByUsuarioId(int usuarioId)
    {
        var responses = await _likeUseCase.GetLikesByUsuarioIdAsync(usuarioId);
        return Ok(responses);
    }

    [HttpGet("count/blog/{blogId}")]
    public async Task<ActionResult<int>> CountLikesByBlogId(int blogId)
    {
        var count = await _likeUseCase.CountLikesByBlogIdAsync(blogId);
        return Ok(count);
    }

    [HttpGet("count/comentario/{comentarioId}")]
    public async Task<ActionResult<int>> CountLikesByComentarioId(int comentarioId)
    {
        var count = await _likeUseCase.CountLikesByComentarioIdAsync(comentarioId);
        return Ok(count);
    }

    [HttpGet("check/blog")]
    public async Task<ActionResult<bool>> HasUserLikedBlog([FromQuery] int blogId, [FromQuery] int usuarioId)
    {
        var hasLiked = await _likeUseCase.HasUserLikedBlogAsync(blogId, usuarioId);
        return Ok(hasLiked);
    }

    [HttpGet("check/comentario")]
    public async Task<ActionResult<bool>> HasUserLikedComentario([FromQuery] int comentarioId, [FromQuery] int usuarioId)
    {
        var hasLiked = await _likeUseCase.HasUserLikedComentarioAsync(comentarioId, usuarioId);
        return Ok(hasLiked);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteLike(int id)
    {
        await _likeUseCase.DeleteLikeAsync(id);
        return NoContent();
    }
}
