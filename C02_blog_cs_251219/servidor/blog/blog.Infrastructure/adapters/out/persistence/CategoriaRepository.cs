using blog.Infrastructure.Persistence.Context;
using blog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class CategoriaRepository
{
    private readonly ApplicationDbContext _context;

    public CategoriaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CategoriaEntity> SaveAsync(CategoriaEntity entity)
    {
        if (entity.Id == 0)
        {
            await _context.Categorias.AddAsync(entity);
        }
        else
        {
            _context.Categorias.Update(entity);
        }
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<CategoriaEntity?> FindByIdAsync(int id)
    {
        return await _context.Categorias
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<CategoriaEntity>> FindAllAsync()
    {
        return await _context.Categorias.ToListAsync();
    }

    public async Task<IEnumerable<CategoriaEntity>> FindAllActiveAsync()
    {
        return await _context.Categorias
            .Where(c => c.Activo == 1)
            .ToListAsync();
    }

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await _context.Categorias.FindAsync(id);
        if (entity != null)
        {
            entity.Activo = 0; // Eliminación lógica
            _context.Categorias.Update(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _context.Categorias.AnyAsync(c => c.Id == id);
    }
}
