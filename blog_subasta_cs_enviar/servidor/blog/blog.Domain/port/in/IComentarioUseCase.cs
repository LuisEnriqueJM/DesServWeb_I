using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;

namespace blog.Domain.Port.In;

public interface IComentarioUseCase
{
    Task<ComentarioResponse> CreateComentarioAsync(ComentarioRequest request);
    Task<ComentarioResponse> UpdateComentarioAsync(int id, ComentarioRequest request);
    Task<ComentarioResponse> GetComentarioByIdAsync(int id);
    Task<IEnumerable<ComentarioResponse>> GetAllComentariosAsync();
    Task<IEnumerable<ComentarioResponse>> GetAllActiveComentariosAsync();
    Task DeleteComentarioAsync(int id);
    Task<IEnumerable<ComentarioResponse>> GetComentariosByBlogIdAsync(int blogId);
    Task<IEnumerable<ComentarioResponse>> GetComentariosByUsuarioIdAsync(int usuarioId);
}
