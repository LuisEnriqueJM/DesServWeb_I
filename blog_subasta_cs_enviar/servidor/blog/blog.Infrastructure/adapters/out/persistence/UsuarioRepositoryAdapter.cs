using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Infrastructure.Mappers;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class UsuarioRepositoryAdapter : IUsuarioRepositoryPort
{
    private readonly UsuarioRepository _usuarioRepository;
    private readonly UsuarioMapper _usuarioMapper;

    public UsuarioRepositoryAdapter(UsuarioRepository usuarioRepository, UsuarioMapper usuarioMapper)
    {
        _usuarioRepository = usuarioRepository;
        _usuarioMapper = usuarioMapper;
    }

    public async Task<Usuario> SaveAsync(Usuario usuario)
    {
        var entity = _usuarioMapper.ToEntity(usuario);

        // Hash password if it's a new user or if password was changed
        // BCrypt hashed passwords start with "$2a$", "$2b$", or "$2y$"
        if (!string.IsNullOrEmpty(entity.Clave) && !entity.Clave.StartsWith("$2"))
        {
            entity.Clave = BCrypt.Net.BCrypt.HashPassword(entity.Clave);
        }

        var savedEntity = await _usuarioRepository.SaveAsync(entity);
        return _usuarioMapper.ToDomain(savedEntity);
    }

    public async Task<Usuario?> FindByIdAsync(int id)
    {
        var entity = await _usuarioRepository.FindByIdAsync(id);
        return entity != null ? _usuarioMapper.ToDomain(entity) : null;
    }

    public async Task<Usuario?> FindByLoginAsync(string login)
    {
        var entity = await _usuarioRepository.FindByLoginAsync(login);
        return entity != null ? _usuarioMapper.ToDomain(entity) : null;
    }

    public async Task<IEnumerable<Usuario>> FindAllAsync()
    {
        var entities = await _usuarioRepository.FindAllAsync();
        return entities.Select(_usuarioMapper.ToDomain);
    }

    public async Task<IEnumerable<Usuario>> FindAllActiveAsync()
    {
        var entities = await _usuarioRepository.FindAllActiveAsync();
        return entities.Select(_usuarioMapper.ToDomain);
    }

    public async Task DeleteByIdAsync(int id)
    {
        await _usuarioRepository.DeleteByIdAsync(id);
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _usuarioRepository.ExistsByIdAsync(id);
    }

    public async Task UpdateUsuarioRolesAsync(int usuarioId, List<int> roleIds)
    {
        await _usuarioRepository.UpdateUsuarioRolesAsync(usuarioId, roleIds);
    }
}
