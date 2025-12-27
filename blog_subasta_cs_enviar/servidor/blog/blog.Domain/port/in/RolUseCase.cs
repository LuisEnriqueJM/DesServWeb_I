using System.Collections.Generic;
using System.Threading.Tasks;
using blog.Domain.entities;

namespace blog.Domain.Port.In
{
    public interface RolUseCase
    {
        Task<Rol> GetRolByIdAsync(int id);
        Task<IEnumerable<Rol>> GetAllRolesAsync();
        Task CreateRolAsync(Rol rol);
        Task UpdateRolAsync(Rol rol);
        Task DeleteRolAsync(int id);
    }
}