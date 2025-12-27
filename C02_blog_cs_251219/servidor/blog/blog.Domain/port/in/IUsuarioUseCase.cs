using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;

namespace blog.Domain.Port.In;

public interface IUsuarioUseCase
{
    Task<UsuarioResponse> CreateUsuarioAsync(UsuarioRequest request);
    Task<UsuarioResponse> UpdateUsuarioAsync(int id, UsuarioUpdateRequest request);
    Task<UsuarioResponse> GetUsuarioByIdAsync(int id);
    Task<IEnumerable<UsuarioResponse>> GetAllUsuariosAsync();
    Task<IEnumerable<UsuarioResponse>> GetAllActiveUsuariosAsync();
    Task DeleteUsuarioAsync(int id);
}
