using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Infrastructure.Mappers;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class ComentarioRepositoryAdapter : IComentarioRepositoryPort
{
    private readonly ComentarioRepository _comentarioRepository;
    private readonly ComentarioMapper _comentarioMapper;

    public ComentarioRepositoryAdapter(ComentarioRepository comentarioRepository, ComentarioMapper comentarioMapper)
    {
        _comentarioRepository = comentarioRepository;
        _comentarioMapper = comentarioMapper;
    }

    public async Task<Comentario> SaveAsync(Comentario comentario)
    {
        var entity = _comentarioMapper.ToEntity(comentario);
        var savedEntity = await _comentarioRepository.SaveAsync(entity);
        return _comentarioMapper.ToDomain(savedEntity);
    }

    public async Task<Comentario?> FindByIdAsync(int id)
    {
        var entity = await _comentarioRepository.FindByIdAsync(id);
        return entity != null ? _comentarioMapper.ToDomain(entity) : null;
    }

    public async Task<IEnumerable<Comentario>> FindAllAsync()
    {
        var entities = await _comentarioRepository.FindAllAsync();
        return entities.Select(_comentarioMapper.ToDomain);
    }

    public async Task<IEnumerable<Comentario>> FindAllActiveAsync()
    {
        var entities = await _comentarioRepository.FindAllActiveAsync();
        return entities.Select(_comentarioMapper.ToDomain);
    }

    public async Task DeleteByIdAsync(int id)
    {
        await _comentarioRepository.DeleteByIdAsync(id);
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _comentarioRepository.ExistsByIdAsync(id);
    }

    public async Task<IEnumerable<Comentario>> FindByBlogIdAsync(int blogId)
    {
        var entities = await _comentarioRepository.FindByBlogIdAsync(blogId);
        return entities.Select(_comentarioMapper.ToDomain);
    }

    public async Task<IEnumerable<Comentario>> FindByUsuarioIdAsync(int usuarioId)
    {
        var entities = await _comentarioRepository.FindByUsuarioIdAsync(usuarioId);
        return entities.Select(_comentarioMapper.ToDomain);
    }
}
