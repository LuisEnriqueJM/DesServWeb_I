using blog.Infrastructure.Persistence.Context;
using blog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace blog.Infrastructure.Adapters.Out.Persistence;

public class LikeRepository
{
    private readonly ApplicationDbContext _context;

    public LikeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<LikeEntity> SaveAsync(LikeEntity entity)
    {
        if (entity.Id == 0)
        {
            await _context.Likes.AddAsync(entity);
        }
        else
        {
            _context.Likes.Update(entity);
        }
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<LikeEntity?> FindByIdAsync(int id)
    {
        return await _context.Likes
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<IEnumerable<LikeEntity>> FindAllAsync()
    {
        return await _context.Likes.ToListAsync();
    }

    public async Task<IEnumerable<LikeEntity>> FindAllActiveAsync()
    {
        return await _context.Likes
            .Where(l => l.Activo == 1)
            .ToListAsync();
    }

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await _context.Likes.FindAsync(id);
        if (entity != null)
        {
            entity.Activo = 0; // Eliminación lógica
            _context.Likes.Update(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _context.Likes.AnyAsync(l => l.Id == id);
    }

    public async Task<IEnumerable<LikeEntity>> FindByBlogIdAsync(int blogId)
    {
        return await _context.Likes
            .Where(l => l.IdBlog == blogId)
            .ToListAsync();
    }

    public async Task<IEnumerable<LikeEntity>> FindByComentarioIdAsync(int comentarioId)
    {
        return await _context.Likes
            .Where(l => l.IdComentario == comentarioId)
            .ToListAsync();
    }

    public async Task<IEnumerable<LikeEntity>> FindByUsuarioIdAsync(int usuarioId)
    {
        return await _context.Likes
            .Where(l => l.IdUsuario == usuarioId)
            .ToListAsync();
    }

    public async Task<int> CountByBlogIdAsync(int blogId)
    {
        return await _context.Likes
            .Where(l => l.IdBlog == blogId)
            .CountAsync();
    }

    public async Task<int> CountByComentarioIdAsync(int comentarioId)
    {
        return await _context.Likes
            .Where(l => l.IdComentario == comentarioId)
            .CountAsync();
    }

    public async Task<bool> ExistsByBlogAndUsuarioAsync(int blogId, int usuarioId)
    {
        return await _context.Likes
            .AnyAsync(l => l.IdBlog == blogId && l.IdUsuario == usuarioId);
    }

    public async Task<bool> ExistsByComentarioAndUsuarioAsync(int comentarioId, int usuarioId)
    {
        return await _context.Likes
            .AnyAsync(l => l.IdComentario == comentarioId && l.IdUsuario == usuarioId);
    }

    public async Task<LikeEntity?> FindByBlogAndUsuarioAsync(int blogId, int usuarioId)
    {
        return await _context.Likes
            .FirstOrDefaultAsync(l => l.IdBlog == blogId && l.IdUsuario == usuarioId);
    }

    public async Task<LikeEntity?> FindByComentarioAndUsuarioAsync(int comentarioId, int usuarioId)
    {
        return await _context.Likes
            .FirstOrDefaultAsync(l => l.IdComentario == comentarioId && l.IdUsuario == usuarioId);
    }
}
