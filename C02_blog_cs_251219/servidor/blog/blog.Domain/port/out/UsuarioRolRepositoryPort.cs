using System.Collections.Generic;
using System.Threading.Tasks;
using blog.Domain.entities;

namespace blog.Domain.Port.Out
{
    public interface UsuarioRolRepositoryPort
    {
        Task<UsuarioRol> GetByIdAsync(int id);
        Task<IEnumerable<UsuarioRol>> GetAllAsync();
        Task AddAsync(UsuarioRol usuarioRol);
        Task UpdateAsync(UsuarioRol usuarioRol);
        Task DeleteAsync(int id);
    }
}