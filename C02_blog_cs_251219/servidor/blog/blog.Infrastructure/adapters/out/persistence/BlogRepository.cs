using blog.Infrastructure.Persistence.Context;
using blog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class BlogRepository
{
    private readonly ApplicationDbContext _context;

    public BlogRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BlogEntity> SaveAsync(BlogEntity entity)
    {
        if (entity.Id == 0)
        {
            await _context.Blogs.AddAsync(entity);
        }
        else
        {
            _context.Blogs.Update(entity);
        }
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<BlogEntity?> FindByIdAsync(int id)
    {
        return await _context.Blogs
            .Include(b => b.Usuario)
            .Include(b => b.Categoria)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<IEnumerable<BlogEntity>> FindAllAsync()
    {
        return await _context.Blogs
            .Include(b => b.Usuario)
            .Include(b => b.Categoria)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<BlogEntity>> FindAllActiveAsync()
    {
        return await _context.Blogs
            .Include(b => b.Usuario)
            .Include(b => b.Categoria)
            .AsNoTracking()
            .Where(b => b.Activo == 1)
            .ToListAsync();
    }

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await _context.Blogs.FindAsync(id);
        if (entity != null)
        {
            entity.Activo = 0; // Eliminación lógica
            _context.Blogs.Update(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _context.Blogs.AnyAsync(b => b.Id == id);
    }
}
