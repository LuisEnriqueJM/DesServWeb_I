using blog.Infrastructure.Persistence.Context;
using blog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class RolRepository
{
    private readonly ApplicationDbContext _context;

    public RolRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<RolEntity> SaveAsync(RolEntity entity)
    {
        if (entity.Id == 0)
        {
            await _context.Roles.AddAsync(entity);
        }
        else
        {
            _context.Roles.Update(entity);
        }
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<RolEntity?> FindByIdAsync(int id)
    {
        return await _context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IEnumerable<RolEntity>> FindAllAsync()
    {
        return await _context.Roles.ToListAsync();
    }

    public async Task<IEnumerable<RolEntity>> FindAllActiveAsync()
    {
        return await _context.Roles
            .Where(r => r.Activo == 1)
            .ToListAsync();
    }

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await _context.Roles.FindAsync(id);
        if (entity != null)
        {
            entity.Activo = 0; // Eliminación lógica
            _context.Roles.Update(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _context.Roles.AnyAsync(r => r.Id == id);
    }
}
