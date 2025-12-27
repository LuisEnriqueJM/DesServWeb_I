using blog.Infrastructure.Persistence.Context;
using blog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class UsuarioRepository
{
    private readonly ApplicationDbContext _context;

    public UsuarioRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UsuarioEntity> SaveAsync(UsuarioEntity entity)
    {
        if (entity.Id == 0)
        {
            await _context.Usuarios.AddAsync(entity);
        }
        else
        {
            _context.Usuarios.Update(entity);
        }
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<UsuarioEntity?> FindByIdAsync(int id)
    {
        return await _context.Usuarios
            .Include(u => u.UsuariosRoles)
            .ThenInclude(ur => ur.Rol)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<UsuarioEntity?> FindByLoginAsync(string login)
    {
        return await _context.Usuarios
            .Include(u => u.UsuariosRoles)
            .ThenInclude(ur => ur.Rol)
            .FirstOrDefaultAsync(u => u.Login == login);
    }

    public async Task<IEnumerable<UsuarioEntity>> FindAllAsync()
    {
        return await _context.Usuarios
            .Include(u => u.UsuariosRoles)
            .ThenInclude(ur => ur.Rol)
            .ToListAsync();
    }

    public async Task<IEnumerable<UsuarioEntity>> FindAllActiveAsync()
    {
        return await _context.Usuarios
            .Include(u => u.UsuariosRoles)
            .ThenInclude(ur => ur.Rol)
            .Where(u => u.Activo == 1)
            .ToListAsync();
    }

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await _context.Usuarios.FindAsync(id);
        if (entity != null)
        {
            entity.Activo = 0; // Eliminación lógica
            _context.Usuarios.Update(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _context.Usuarios.AnyAsync(u => u.Id == id);
    }

    public async Task UpdateUsuarioRolesAsync(int usuarioId, List<int> roleIds)
    {
        // Eliminar todos los roles actuales del usuario
        var existingRoles = await _context.Set<UsuarioRolEntity>()
            .Where(ur => ur.IdUsuario == usuarioId)
            .ToListAsync();

        _context.Set<UsuarioRolEntity>().RemoveRange(existingRoles);

        // Agregar los nuevos roles
        if (roleIds != null && roleIds.Any())
        {
            var newRoles = roleIds.Select(roleId => new UsuarioRolEntity
            {
                IdUsuario = usuarioId,
                IdRol = roleId
            }).ToList();

            await _context.Set<UsuarioRolEntity>().AddRangeAsync(newRoles);
        }

        await _context.SaveChangesAsync();
    }
}
