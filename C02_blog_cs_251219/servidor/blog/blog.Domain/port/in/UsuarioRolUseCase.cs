using System.Collections.Generic;
using System.Threading.Tasks;
using blog.Domain.entities;

namespace blog.Domain.Port.In
{
    public interface UsuarioRolUseCase
    {
        Task<UsuarioRol> GetUsuarioRolByIdAsync(int id);
        Task<IEnumerable<UsuarioRol>> GetAllUsuarioRolesAsync();
        Task CreateUsuarioRolAsync(UsuarioRol usuarioRol);
        Task UpdateUsuarioRolAsync(UsuarioRol usuarioRol);
        Task DeleteUsuarioRolAsync(int id);
    }
}