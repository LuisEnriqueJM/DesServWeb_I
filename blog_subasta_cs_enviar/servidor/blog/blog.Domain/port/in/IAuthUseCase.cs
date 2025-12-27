using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;

namespace blog.Domain.Port.In;

public interface IAuthUseCase
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
}
