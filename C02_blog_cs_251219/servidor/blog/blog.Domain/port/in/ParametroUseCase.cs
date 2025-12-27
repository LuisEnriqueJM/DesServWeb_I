using System.Collections.Generic;
using System.Threading.Tasks;
using blog.Domain.entities;

namespace blog.Domain.Port.In
{
    public interface ParametroUseCase
    {
        Task<Parametro> GetParametroByIdAsync(int id);
        Task<IEnumerable<Parametro>> GetAllParametrosAsync();
        Task CreateParametroAsync(Parametro parametro);
        Task UpdateParametroAsync(Parametro parametro);
        Task DeleteParametroAsync(int id);
    }
}