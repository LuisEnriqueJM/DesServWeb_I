using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Infrastructure.Mappers;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class BlogRepositoryAdapter : IBlogRepositoryPort
{
    private readonly BlogRepository _blogRepository;
    private readonly BlogMapper _blogMapper;

    public BlogRepositoryAdapter(BlogRepository blogRepository, BlogMapper blogMapper)
    {
        _blogRepository = blogRepository;
        _blogMapper = blogMapper;
    }

    public async Task<Blog> SaveAsync(Blog blog)
    {
        var entity = _blogMapper.ToEntity(blog);
        var savedEntity = await _blogRepository.SaveAsync(entity);
        return _blogMapper.ToDomain(savedEntity);
    }

    public async Task<Blog?> FindByIdAsync(int id)
    {
        var entity = await _blogRepository.FindByIdAsync(id);
        return entity != null ? _blogMapper.ToDomain(entity) : null;
    }

    public async Task<IEnumerable<Blog>> FindAllAsync()
    {
        var entities = await _blogRepository.FindAllAsync();
        return entities.Select(_blogMapper.ToDomain);
    }

    public async Task<IEnumerable<Blog>> FindAllActiveAsync()
    {
        var entities = await _blogRepository.FindAllActiveAsync();
        return entities.Select(_blogMapper.ToDomain);
    }

    public async Task DeleteByIdAsync(int id)
    {
        await _blogRepository.DeleteByIdAsync(id);
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _blogRepository.ExistsByIdAsync(id);
    }
}
