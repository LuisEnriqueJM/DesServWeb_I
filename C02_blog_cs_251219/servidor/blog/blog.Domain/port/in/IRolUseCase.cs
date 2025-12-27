using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;

namespace blog.Domain.Port.In;

public interface IRolUseCase
{
    Task<RolResponse> CreateRolAsync(RolRequest request);
    Task<RolResponse> UpdateRolAsync(int id, RolRequest request);
    Task<RolResponse> GetRolByIdAsync(int id);
    Task<IEnumerable<RolResponse>> GetAllRolesAsync();
    Task<IEnumerable<RolResponse>> GetAllActiveRolesAsync();
    Task DeleteRolAsync(int id);
}
