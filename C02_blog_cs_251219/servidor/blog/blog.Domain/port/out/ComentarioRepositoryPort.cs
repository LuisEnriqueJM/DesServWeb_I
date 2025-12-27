using blog.Domain.Models;

namespace blog.Domain.Port.Out;

public interface IComentarioRepositoryPort
{
    Task<Comentario> SaveAsync(Comentario comentario);
    Task<Comentario?> FindByIdAsync(int id);
    Task<IEnumerable<Comentario>> FindAllAsync();
    Task<IEnumerable<Comentario>> FindAllActiveAsync();
    Task DeleteByIdAsync(int id);
    Task<bool> ExistsByIdAsync(int id);
    Task<IEnumerable<Comentario>> FindByBlogIdAsync(int blogId);
    Task<IEnumerable<Comentario>> FindByUsuarioIdAsync(int usuarioId);
}