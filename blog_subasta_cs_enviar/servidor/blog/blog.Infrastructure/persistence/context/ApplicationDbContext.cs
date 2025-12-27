using Microsoft.EntityFrameworkCore;
using blog.Infrastructure.Persistence.Entities;

namespace blog.Infrastructure.Persistence.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<CategoriaEntity> Categorias { get; set; }
    public DbSet<BlogEntity> Blogs { get; set; }

    public DbSet<RolEntity> Roles { get; set; }
    public DbSet<UsuarioEntity> Usuarios { get; set; }
    public DbSet<ComentarioEntity> Comentarios { get; set; }
    public DbSet<LikeEntity> Likes { get; set; }
    public DbSet<TagEntity> Tags { get; set; }
    public DbSet<ParametroEntity> Parametros { get; set; }
    public DbSet<BlogTagEntity> BlogTags { get; set; }
    public DbSet<UsuarioRolEntity> UsuarioRoles { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de relaciones
        modelBuilder.Entity<BlogEntity>()
            .HasOne(b => b.Categoria)
            .WithMany(c => c.Blogs)
            .HasForeignKey(b => b.IdCategoria)
            .HasConstraintName("fk_blogs_categorias");

        modelBuilder.Entity<BlogEntity>()
            .HasOne(b => b.Usuario)
            .WithMany(u => u.Blogs)
            .HasForeignKey(b => b.IdUsuario)
            .HasConstraintName("fk_blogs_usuarios");

        modelBuilder.Entity<ComentarioEntity>()
            .HasOne(c => c.Blog)
            .WithMany()
            .HasForeignKey(c => c.IdBlog)
            .HasConstraintName("fk_comentarios_blogs");

        modelBuilder.Entity<ComentarioEntity>()
            .HasOne(c => c.Usuario)
            .WithMany(u => u.Comentarios)
            .HasForeignKey(c => c.IdUsuario)
            .HasConstraintName("fk_comentarios_usuarios");

        modelBuilder.Entity<LikeEntity>()
            .HasOne(l => l.Usuario)
            .WithMany(u => u.Likes)
            .HasForeignKey(l => l.IdUsuario)
            .HasConstraintName("fk_likes_usuarios");

        modelBuilder.Entity<LikeEntity>()
            .HasOne(l => l.Blog)
            .WithMany()
            .HasForeignKey(l => l.IdBlog)
            .HasConstraintName("fk_likes_blogs");

        modelBuilder.Entity<LikeEntity>()
            .HasOne(l => l.Comentario)
            .WithMany(c => c.Likes)
            .HasForeignKey(l => l.IdComentario)
            .HasConstraintName("fk_likes_comentarios");

        modelBuilder.Entity<BlogTagEntity>()
            .HasOne(bt => bt.Blog)
            .WithMany()
            .HasForeignKey(bt => bt.IdBlog)
            .HasConstraintName("fk_blogtags_blogs");

        modelBuilder.Entity<BlogTagEntity>()
            .HasOne(bt => bt.Tag)
            .WithMany(t => t.BlogTags)
            .HasForeignKey(bt => bt.IdTag)
            .HasConstraintName("fk_blogtags_tags");

        modelBuilder.Entity<UsuarioRolEntity>()
            .HasKey(ur => new { ur.IdUsuario, ur.IdRol });

        modelBuilder.Entity<UsuarioRolEntity>()
            .HasOne(ur => ur.Usuario)
            .WithMany(u => u.UsuariosRoles)
            .HasForeignKey(ur => ur.IdUsuario)
            .HasConstraintName("fk_usuario_rol_usuario");

        modelBuilder.Entity<UsuarioRolEntity>()
            .HasOne(ur => ur.Rol)
            .WithMany(r => r.UsuariosRoles)
            .HasForeignKey(ur => ur.IdRol)
            .HasConstraintName("fk_usuario_rol_rol");
    }
}
