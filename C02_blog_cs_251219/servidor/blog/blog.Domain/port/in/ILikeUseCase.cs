using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;

namespace blog.Domain.Port.In;

public interface ILikeUseCase
{
    Task<LikeResponse> CreateLikeAsync(LikeRequest request);
    Task<LikeResponse> UpdateLikeAsync(int id, LikeRequest request);
    Task<LikeResponse> GetLikeByIdAsync(int id);
    Task<IEnumerable<LikeResponse>> GetAllLikesAsync();
    Task<IEnumerable<LikeResponse>> GetAllActiveLikesAsync();
    Task DeleteLikeAsync(int id);
    Task<IEnumerable<LikeResponse>> GetLikesByBlogIdAsync(int blogId);
    Task<IEnumerable<LikeResponse>> GetLikesByComentarioIdAsync(int comentarioId);
    Task<IEnumerable<LikeResponse>> GetLikesByUsuarioIdAsync(int usuarioId);
    Task<int> CountLikesByBlogIdAsync(int blogId);
    Task<int> CountLikesByComentarioIdAsync(int comentarioId);
    Task<bool> HasUserLikedBlogAsync(int blogId, int usuarioId);
    Task<bool> HasUserLikedComentarioAsync(int comentarioId, int usuarioId);
    Task<LikeResponse> ToggleLikeAsync(LikeRequest request);
}
