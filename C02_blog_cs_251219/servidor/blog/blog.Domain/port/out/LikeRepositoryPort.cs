using blog.Domain.Models;

namespace blog.Domain.Port.Out;

public interface ILikeRepositoryPort
{
    Task<Like> SaveAsync(Like like);
    Task<Like?> FindByIdAsync(int id);
    Task<IEnumerable<Like>> FindAllAsync();
    Task<IEnumerable<Like>> FindAllActiveAsync();
    Task DeleteByIdAsync(int id);
    Task<bool> ExistsByIdAsync(int id);
    Task<IEnumerable<Like>> FindByBlogIdAsync(int blogId);
    Task<IEnumerable<Like>> FindByComentarioIdAsync(int comentarioId);
    Task<IEnumerable<Like>> FindByUsuarioIdAsync(int usuarioId);
    Task<int> CountByBlogIdAsync(int blogId);
    Task<int> CountByComentarioIdAsync(int comentarioId);
    Task<bool> ExistsByBlogAndUsuarioAsync(int blogId, int usuarioId);
    Task<bool> ExistsByComentarioAndUsuarioAsync(int comentarioId, int usuarioId);
    Task<Like?> FindByBlogAndUsuarioAsync(int blogId, int usuarioId);
    Task<Like?> FindByComentarioAndUsuarioAsync(int comentarioId, int usuarioId);
}