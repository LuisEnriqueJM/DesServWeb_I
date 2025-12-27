using blog.Domain.Models;

namespace blog.Domain.Port.Out;

public interface IParametroRepositoryPort
{
    Task<Parametro> SaveAsync(Parametro parametro);
    Task<Parametro?> FindByIdAsync(int id);
    Task<IEnumerable<Parametro>> FindAllAsync();
    Task<IEnumerable<Parametro>> FindAllActiveAsync();
    Task DeleteByIdAsync(int id);
    Task<bool> ExistsByIdAsync(int id);
}