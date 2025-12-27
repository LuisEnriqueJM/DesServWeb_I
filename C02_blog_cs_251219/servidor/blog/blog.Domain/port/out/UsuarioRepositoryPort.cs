using blog.Domain.Models;

namespace blog.Domain.Port.Out;

public interface IUsuarioRepositoryPort
{
    Task<Usuario> SaveAsync(Usuario usuario);
    Task<Usuario?> FindByIdAsync(int id);
    Task<Usuario?> FindByLoginAsync(string login);
    Task<IEnumerable<Usuario>> FindAllAsync();
    Task<IEnumerable<Usuario>> FindAllActiveAsync();
    Task DeleteByIdAsync(int id);
    Task<bool> ExistsByIdAsync(int id);
    Task UpdateUsuarioRolesAsync(int usuarioId, List<int> roleIds);
}