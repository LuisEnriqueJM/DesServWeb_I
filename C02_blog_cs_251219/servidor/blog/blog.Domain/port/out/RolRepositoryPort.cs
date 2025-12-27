using blog.Domain.Models;

namespace blog.Domain.Port.Out;

public interface IRolRepositoryPort
{
    Task<Rol> SaveAsync(Rol rol);
    Task<Rol?> FindByIdAsync(int id);
    Task<IEnumerable<Rol>> FindAllAsync();
    Task<IEnumerable<Rol>> FindAllActiveAsync();
    Task DeleteByIdAsync(int id);
    Task<bool> ExistsByIdAsync(int id);
}