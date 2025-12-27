using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Infrastructure.Mappers;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class RolRepositoryAdapter : IRolRepositoryPort
{
    private readonly RolRepository _rolRepository;
    private readonly RolMapper _rolMapper;

    public RolRepositoryAdapter(RolRepository rolRepository, RolMapper rolMapper)
    {
        _rolRepository = rolRepository;
        _rolMapper = rolMapper;
    }

    public async Task<Rol> SaveAsync(Rol rol)
    {
        var entity = _rolMapper.ToEntity(rol);
        var savedEntity = await _rolRepository.SaveAsync(entity);
        return _rolMapper.ToDomain(savedEntity);
    }

    public async Task<Rol?> FindByIdAsync(int id)
    {
        var entity = await _rolRepository.FindByIdAsync(id);
        return entity != null ? _rolMapper.ToDomain(entity) : null;
    }

    public async Task<IEnumerable<Rol>> FindAllAsync()
    {
        var entities = await _rolRepository.FindAllAsync();
        return entities.Select(_rolMapper.ToDomain);
    }

    public async Task<IEnumerable<Rol>> FindAllActiveAsync()
    {
        var entities = await _rolRepository.FindAllActiveAsync();
        return entities.Select(_rolMapper.ToDomain);
    }

    public async Task DeleteByIdAsync(int id)
    {
        await _rolRepository.DeleteByIdAsync(id);
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _rolRepository.ExistsByIdAsync(id);
    }
}
