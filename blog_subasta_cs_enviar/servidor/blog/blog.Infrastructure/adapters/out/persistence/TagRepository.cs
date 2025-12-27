using blog.Infrastructure.Persistence.Context;
using blog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class TagRepository
{
    private readonly ApplicationDbContext _context;

    public TagRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TagEntity> SaveAsync(TagEntity entity)
    {
        if (entity.Id == 0)
        {
            await _context.Tags.AddAsync(entity);
        }
        else
        {
            _context.Tags.Update(entity);
        }
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<TagEntity?> FindByIdAsync(int id)
    {
        return await _context.Tags
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<TagEntity>> FindAllAsync()
    {
        return await _context.Tags.ToListAsync();
    }

    public async Task<IEnumerable<TagEntity>> FindAllActiveAsync()
    {
        return await _context.Tags
            .Where(t => t.Activo == 1)
            .ToListAsync();
    }

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await _context.Tags.FindAsync(id);
        if (entity != null)
        {
            entity.Activo = 0; // Eliminación lógica
            _context.Tags.Update(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _context.Tags.AnyAsync(t => t.Id == id);
    }
}
