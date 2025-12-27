using System.Collections.Generic;
using System.Threading.Tasks;
using blog.Domain.entities;

namespace blog.Domain.Port.In
{
    public interface ComentarioUseCase
    {
        Task<Comentario> GetComentarioByIdAsync(int id);
        Task<IEnumerable<Comentario>> GetAllComentariosAsync();
        Task CreateComentarioAsync(Comentario comentario);
        Task UpdateComentarioAsync(Comentario comentario);
        Task DeleteComentarioAsync(int id);
    }
}