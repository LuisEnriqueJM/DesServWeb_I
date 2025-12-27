using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Exceptions;
using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Domain.Services.Interfaces;

namespace blog.Domain.Services.Implementation;

public class BlogDomainService : IBlogDomainService
{
    private readonly IBlogRepositoryPort _blogRepositoryPort;

    public BlogDomainService(IBlogRepositoryPort blogRepositoryPort)
    {
        _blogRepositoryPort = blogRepositoryPort;
    }

    public async Task<BlogResponse> CreateBlogAsync(BlogRequest request)
    {
        var blog = Blog.Crear(request.IdUsuario, request.IdCategoria, request.Titulo, request.Contenido, request.UrlImagen);
        var savedBlog = await _blogRepositoryPort.SaveAsync(blog);
        return MapToResponse(savedBlog);
    }

    public async Task<BlogResponse> UpdateBlogAsync(int id, BlogRequest request)
    {
        var blog = await _blogRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Blog", "id", id);

        blog.Actualizar(request.Titulo, request.Contenido, request.IdCategoria, request.UrlImagen);

        var updatedBlog = await _blogRepositoryPort.SaveAsync(blog);
        return MapToResponse(updatedBlog);
    }

    public async Task<BlogResponse> GetBlogByIdAsync(int id)
    {
        var blog = await _blogRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Blog", "id", id);

        return MapToResponse(blog);
    }

    public async Task<IEnumerable<BlogResponse>> GetAllBlogsAsync()
    {
        var blogs = await _blogRepositoryPort.FindAllAsync();
        return blogs.Select(MapToResponse);
    }

    public async Task<IEnumerable<BlogResponse>> GetAllActiveBlogsAsync()
    {
        var blogs = await _blogRepositoryPort.FindAllActiveAsync();
        return blogs.Select(MapToResponse);
    }

    public async Task DeleteBlogAsync(int id)
    {
        if (!await _blogRepositoryPort.ExistsByIdAsync(id))
        {
            throw new ResourceNotFoundException("Blog", "id", id);
        }

        await _blogRepositoryPort.DeleteByIdAsync(id);
    }

    public async Task<BlogResponse> ActivateBlogAsync(int id)
    {
        var blog = await _blogRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Blog", "id", id);

        blog.Activar();
        var activatedBlog = await _blogRepositoryPort.SaveAsync(blog);
        return MapToResponse(activatedBlog);
    }

    private static BlogResponse MapToResponse(Blog blog)
    {
        return new BlogResponse
        {
            Id = blog.Id ?? 0,
            Titulo = blog.Titulo,
            Contenido = blog.Contenido,
            UrlImagen = blog.UrlImagen,
            IdUsuario = blog.IdUsuario,
            IdCategoria = blog.IdCategoria,
            FechaCreacion = blog.FechaCreacion,
            FechaActualizacion = blog.FechaActualizacion,
            Activo = blog.Activo,
            Usuario = blog.Usuario != null ? new UsuarioResponse
            {
                Id = blog.Usuario.Id ?? 0,
                Nombre = blog.Usuario.Nombre,
                Documento = blog.Usuario.Documento,
                DocumentoNumero = blog.Usuario.DocumentoNumero,
                Direccion = blog.Usuario.Direccion,
                Telefono = blog.Usuario.Telefono,
                Email = blog.Usuario.Email,
                Login = blog.Usuario.Login,
                FechaCreacion = blog.Usuario.FechaCreacion,
                FechaActualizacion = blog.Usuario.FechaActualizacion,
                Activo = blog.Usuario.Activo
            } : null,
            Categoria = blog.Categoria != null ? new CategoriaResponse
            {
                Id = blog.Categoria.Id ?? 0,
                Nombre = blog.Categoria.Nombre,
                Descripcion = blog.Categoria.Descripcion,
                FechaCreacion = blog.Categoria.FechaCreacion,
                FechaActualizacion = blog.Categoria.FechaActualizacion,
                Activo = blog.Categoria.Activo
            } : null
        };
    }
}