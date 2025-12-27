using System.Collections.Generic;
using System.Threading.Tasks;
using blog.Domain.entities;

namespace blog.Domain.Port.In
{
    public interface LikeUseCase
    {
        Task<Like> GetLikeByIdAsync(int id);
        Task<IEnumerable<Like>> GetAllLikesAsync();
        Task CreateLikeAsync(Like like);
        Task UpdateLikeAsync(Like like);
        Task DeleteLikeAsync(int id);
    }
}