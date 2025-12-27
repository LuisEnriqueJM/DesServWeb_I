using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Infrastructure.Mappers;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class LikeRepositoryAdapter : ILikeRepositoryPort
{
    private readonly LikeRepository _likeRepository;
    private readonly LikeMapper _likeMapper;

    public LikeRepositoryAdapter(LikeRepository likeRepository, LikeMapper likeMapper)
    {
        _likeRepository = likeRepository;
        _likeMapper = likeMapper;
    }

    public async Task<Like> SaveAsync(Like like)
    {
        var entity = _likeMapper.ToEntity(like);
        var savedEntity = await _likeRepository.SaveAsync(entity);
        return _likeMapper.ToDomain(savedEntity);
    }

    public async Task<Like?> FindByIdAsync(int id)
    {
        var entity = await _likeRepository.FindByIdAsync(id);
        return entity != null ? _likeMapper.ToDomain(entity) : null;
    }

    public async Task<IEnumerable<Like>> FindAllAsync()
    {
        var entities = await _likeRepository.FindAllAsync();
        return entities.Select(_likeMapper.ToDomain);
    }

    public async Task<IEnumerable<Like>> FindAllActiveAsync()
    {
        var entities = await _likeRepository.FindAllActiveAsync();
        return entities.Select(_likeMapper.ToDomain);
    }

    public async Task DeleteByIdAsync(int id)
    {
        await _likeRepository.DeleteByIdAsync(id);
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _likeRepository.ExistsByIdAsync(id);
    }

    public async Task<IEnumerable<Like>> FindByBlogIdAsync(int blogId)
    {
        var entities = await _likeRepository.FindByBlogIdAsync(blogId);
        return entities.Select(_likeMapper.ToDomain);
    }

    public async Task<IEnumerable<Like>> FindByComentarioIdAsync(int comentarioId)
    {
        var entities = await _likeRepository.FindByComentarioIdAsync(comentarioId);
        return entities.Select(_likeMapper.ToDomain);
    }

    public async Task<IEnumerable<Like>> FindByUsuarioIdAsync(int usuarioId)
    {
        var entities = await _likeRepository.FindByUsuarioIdAsync(usuarioId);
        return entities.Select(_likeMapper.ToDomain);
    }

    public async Task<int> CountByBlogIdAsync(int blogId)
    {
        return await _likeRepository.CountByBlogIdAsync(blogId);
    }

    public async Task<int> CountByComentarioIdAsync(int comentarioId)
    {
        return await _likeRepository.CountByComentarioIdAsync(comentarioId);
    }

    public async Task<bool> ExistsByBlogAndUsuarioAsync(int blogId, int usuarioId)
    {
        return await _likeRepository.ExistsByBlogAndUsuarioAsync(blogId, usuarioId);
    }

    public async Task<bool> ExistsByComentarioAndUsuarioAsync(int comentarioId, int usuarioId)
    {
        return await _likeRepository.ExistsByComentarioAndUsuarioAsync(comentarioId, usuarioId);
    }

    public async Task<Like?> FindByBlogAndUsuarioAsync(int blogId, int usuarioId)
    {
        var entity = await _likeRepository.FindByBlogAndUsuarioAsync(blogId, usuarioId);
        return entity != null ? _likeMapper.ToDomain(entity) : null;
    }

    public async Task<Like?> FindByComentarioAndUsuarioAsync(int comentarioId, int usuarioId)
    {
        var entity = await _likeRepository.FindByComentarioAndUsuarioAsync(comentarioId, usuarioId);
        return entity != null ? _likeMapper.ToDomain(entity) : null;
    }
}
