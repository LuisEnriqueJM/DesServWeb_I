using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;

namespace blog.Domain.Port.In;

public interface IParametroUseCase
{
    Task<ParametroResponse> CreateParametroAsync(ParametroRequest request);
    Task<ParametroResponse> UpdateParametroAsync(int id, ParametroRequest request);
    Task<ParametroResponse> GetParametroByIdAsync(int id);
    Task<IEnumerable<ParametroResponse>> GetAllParametrosAsync();
    Task<IEnumerable<ParametroResponse>> GetAllActiveParametrosAsync();
    Task DeleteParametroAsync(int id);
}
