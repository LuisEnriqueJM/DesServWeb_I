using blog.Infrastructure.Persistence.Context;
using blog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class ComentarioRepository
{
    private readonly ApplicationDbContext _context;

    public ComentarioRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ComentarioEntity> SaveAsync(ComentarioEntity entity)
    {
        if (entity.Id == 0)
        {
            await _context.Comentarios.AddAsync(entity);
        }
        else
        {
            _context.Comentarios.Update(entity);
        }
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<ComentarioEntity?> FindByIdAsync(int id)
    {
        return await _context.Comentarios
            .Include(c => c.Usuario)
            .Include(c => c.Blog)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<ComentarioEntity>> FindAllAsync()
    {
        return await _context.Comentarios
            .Include(c => c.Usuario)
            .Include(c => c.Blog)
            .ToListAsync();
    }

    public async Task<IEnumerable<ComentarioEntity>> FindAllActiveAsync()
    {
        return await _context.Comentarios
            .Include(c => c.Usuario)
            .Include(c => c.Blog)
            .Where(c => c.Activo == 1)
            .ToListAsync();
    }

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await _context.Comentarios.FindAsync(id);
        if (entity != null)
        {
            entity.Activo = 0; // Eliminación lógica
            _context.Comentarios.Update(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _context.Comentarios.AnyAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<ComentarioEntity>> FindByBlogIdAsync(int blogId)
    {
        return await _context.Comentarios
            .Include(c => c.Usuario)
            .Include(c => c.Blog)
            .Where(c => c.IdBlog == blogId)
            .ToListAsync();
    }

    public async Task<IEnumerable<ComentarioEntity>> FindByUsuarioIdAsync(int usuarioId)
    {
        return await _context.Comentarios
            .Include(c => c.Usuario)
            .Include(c => c.Blog)
            .Where(c => c.IdUsuario == usuarioId)
            .ToListAsync();
    }
}
