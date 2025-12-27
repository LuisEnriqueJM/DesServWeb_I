using blog.Infrastructure.Persistence.Context;
using blog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class ParametroRepository
{
    private readonly ApplicationDbContext _context;

    public ParametroRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ParametroEntity> SaveAsync(ParametroEntity entity)
    {
        if (entity.Id == 0)
        {
            await _context.Parametros.AddAsync(entity);
        }
        else
        {
            _context.Parametros.Update(entity);
        }
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<ParametroEntity?> FindByIdAsync(int id)
    {
        return await _context.Parametros
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<ParametroEntity>> FindAllAsync()
    {
        return await _context.Parametros.ToListAsync();
    }

    public async Task<IEnumerable<ParametroEntity>> FindAllActiveAsync()
    {
        return await _context.Parametros
            .Where(p => p.Activo == 1)
            .ToListAsync();
    }

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await _context.Parametros.FindAsync(id);
        if (entity != null)
        {
            entity.Activo = 0; // Eliminación lógica
            _context.Parametros.Update(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _context.Parametros.AnyAsync(p => p.Id == id);
    }
}
