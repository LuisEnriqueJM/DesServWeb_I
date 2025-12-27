using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Infrastructure.Mappers;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class CategoriaRepositoryAdapter : ICategoriaRepositoryPort
{
    private readonly CategoriaRepository _categoriaRepository;
    private readonly CategoriaMapper _categoriaMapper;

    public CategoriaRepositoryAdapter(CategoriaRepository categoriaRepository, CategoriaMapper categoriaMapper)
    {
        _categoriaRepository = categoriaRepository;
        _categoriaMapper = categoriaMapper;
    }

    public async Task<Categoria> SaveAsync(Categoria categoria)
    {
        var entity = _categoriaMapper.ToEntity(categoria);
        var savedEntity = await _categoriaRepository.SaveAsync(entity);
        return _categoriaMapper.ToDomain(savedEntity);
    }

    public async Task<Categoria?> FindByIdAsync(int id)
    {
        var entity = await _categoriaRepository.FindByIdAsync(id);
        return entity != null ? _categoriaMapper.ToDomain(entity) : null;
    }

    public async Task<IEnumerable<Categoria>> FindAllAsync()
    {
        var entities = await _categoriaRepository.FindAllAsync();
        return entities.Select(_categoriaMapper.ToDomain);
    }

    public async Task<IEnumerable<Categoria>> FindAllActiveAsync()
    {
        var entities = await _categoriaRepository.FindAllActiveAsync();
        return entities.Select(_categoriaMapper.ToDomain);
    }

    public async Task DeleteByIdAsync(int id)
    {
        await _categoriaRepository.DeleteByIdAsync(id);
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _categoriaRepository.ExistsByIdAsync(id);
    }
}
