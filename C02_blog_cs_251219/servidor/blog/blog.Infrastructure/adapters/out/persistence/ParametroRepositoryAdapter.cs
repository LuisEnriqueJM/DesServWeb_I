using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Infrastructure.Mappers;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class ParametroRepositoryAdapter : IParametroRepositoryPort
{
    private readonly ParametroRepository _parametroRepository;
    private readonly ParametroMapper _parametroMapper;

    public ParametroRepositoryAdapter(ParametroRepository parametroRepository, ParametroMapper parametroMapper)
    {
        _parametroRepository = parametroRepository;
        _parametroMapper = parametroMapper;
    }

    public async Task<Parametro> SaveAsync(Parametro parametro)
    {
        var entity = _parametroMapper.ToEntity(parametro);
        var savedEntity = await _parametroRepository.SaveAsync(entity);
        return _parametroMapper.ToDomain(savedEntity);
    }

    public async Task<Parametro?> FindByIdAsync(int id)
    {
        var entity = await _parametroRepository.FindByIdAsync(id);
        return entity != null ? _parametroMapper.ToDomain(entity) : null;
    }

    public async Task<IEnumerable<Parametro>> FindAllAsync()
    {
        var entities = await _parametroRepository.FindAllAsync();
        return entities.Select(_parametroMapper.ToDomain);
    }

    public async Task<IEnumerable<Parametro>> FindAllActiveAsync()
    {
        var entities = await _parametroRepository.FindAllActiveAsync();
        return entities.Select(_parametroMapper.ToDomain);
    }

    public async Task DeleteByIdAsync(int id)
    {
        await _parametroRepository.DeleteByIdAsync(id);
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _parametroRepository.ExistsByIdAsync(id);
    }
}
