using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Infrastructure.Mappers;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class TagRepositoryAdapter : ITagRepositoryPort
{
    private readonly TagRepository _tagRepository;
    private readonly TagMapper _tagMapper;

    public TagRepositoryAdapter(TagRepository tagRepository, TagMapper tagMapper)
    {
        _tagRepository = tagRepository;
        _tagMapper = tagMapper;
    }

    public async Task<Tag> SaveAsync(Tag tag)
    {
        var entity = _tagMapper.ToEntity(tag);
        var savedEntity = await _tagRepository.SaveAsync(entity);
        return _tagMapper.ToDomain(savedEntity);
    }

    public async Task<Tag?> FindByIdAsync(int id)
    {
        var entity = await _tagRepository.FindByIdAsync(id);
        return entity != null ? _tagMapper.ToDomain(entity) : null;
    }

    public async Task<IEnumerable<Tag>> FindAllAsync()
    {
        var entities = await _tagRepository.FindAllAsync();
        return entities.Select(_tagMapper.ToDomain);
    }

    public async Task<IEnumerable<Tag>> FindAllActiveAsync()
    {
        var entities = await _tagRepository.FindAllActiveAsync();
        return entities.Select(_tagMapper.ToDomain);
    }

    public async Task DeleteByIdAsync(int id)
    {
        await _tagRepository.DeleteByIdAsync(id);
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _tagRepository.ExistsByIdAsync(id);
    }
}
