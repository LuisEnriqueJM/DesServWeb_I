using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Exceptions;
using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Domain.Services.Interfaces;

namespace blog.Domain.Services.Implementation;

public class ComentarioDomainService : IComentarioDomainService
{
    private readonly IComentarioRepositoryPort _comentarioRepositoryPort;

    public ComentarioDomainService(IComentarioRepositoryPort comentarioRepositoryPort)
    {
        _comentarioRepositoryPort = comentarioRepositoryPort;
    }

    public async Task<ComentarioResponse> CreateComentarioAsync(ComentarioRequest request)
    {
        var comentario = Comentario.Crear(request.IdBlog, request.IdUsuario, request.Contenido);
        var savedComentario = await _comentarioRepositoryPort.SaveAsync(comentario);
        return MapToResponse(savedComentario);
    }

    public async Task<ComentarioResponse> UpdateComentarioAsync(int id, ComentarioRequest request)
    {
        var comentario = await _comentarioRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Comentario", "id", id);

        comentario.Actualizar(request.Contenido);

        var updatedComentario = await _comentarioRepositoryPort.SaveAsync(comentario);
        return MapToResponse(updatedComentario);
    }

    public async Task<ComentarioResponse> GetComentarioByIdAsync(int id)
    {
        var comentario = await _comentarioRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Comentario", "id", id);

        return MapToResponse(comentario);
    }

    public async Task<IEnumerable<ComentarioResponse>> GetAllComentariosAsync()
    {
        var comentarios = await _comentarioRepositoryPort.FindAllAsync();
        return comentarios.Select(MapToResponse);
    }

    public async Task<IEnumerable<ComentarioResponse>> GetAllActiveComentariosAsync()
    {
        var comentarios = await _comentarioRepositoryPort.FindAllActiveAsync();
        return comentarios.Select(MapToResponse);
    }

    public async Task DeleteComentarioAsync(int id)
    {
        if (!await _comentarioRepositoryPort.ExistsByIdAsync(id))
        {
            throw new ResourceNotFoundException("Comentario", "id", id);
        }

        await _comentarioRepositoryPort.DeleteByIdAsync(id);
    }

    public async Task<IEnumerable<ComentarioResponse>> GetComentariosByBlogIdAsync(int blogId)
    {
        var comentarios = await _comentarioRepositoryPort.FindByBlogIdAsync(blogId);
        return comentarios.Select(MapToResponse);
    }

    public async Task<IEnumerable<ComentarioResponse>> GetComentariosByUsuarioIdAsync(int usuarioId)
    {
        var comentarios = await _comentarioRepositoryPort.FindByUsuarioIdAsync(usuarioId);
        return comentarios.Select(MapToResponse);
    }

    private static ComentarioResponse MapToResponse(Comentario comentario)
    {
        return new ComentarioResponse
        {
            Id = comentario.Id ?? 0,
            IdBlog = comentario.IdBlog,
            IdUsuario = comentario.IdUsuario,
            Contenido = comentario.Contenido,
            FechaCreacion = comentario.FechaCreacion,
            FechaActualizacion = comentario.FechaActualizacion,
            Activo = comentario.Activo,
            Usuario = comentario.Usuario != null ? new UsuarioResponse
            {
                Id = comentario.Usuario.Id ?? 0,
                Nombre = comentario.Usuario.Nombre,
                Documento = comentario.Usuario.Documento,
                DocumentoNumero = comentario.Usuario.DocumentoNumero,
                Direccion = comentario.Usuario.Direccion,
                Telefono = comentario.Usuario.Telefono,
                Email = comentario.Usuario.Email,
                Login = comentario.Usuario.Login,
                FechaCreacion = comentario.Usuario.FechaCreacion,
                FechaActualizacion = comentario.Usuario.FechaActualizacion,
                Activo = comentario.Usuario.Activo
            } : null,
            Blog = comentario.Blog != null ? new BlogResponse
            {
                Id = comentario.Blog.Id ?? 0,
                IdUsuario = comentario.Blog.IdUsuario,
                IdCategoria = comentario.Blog.IdCategoria,
                Titulo = comentario.Blog.Titulo,
                Contenido = comentario.Blog.Contenido,
                FechaCreacion = comentario.Blog.FechaCreacion,
                FechaActualizacion = comentario.Blog.FechaActualizacion,
                Activo = comentario.Blog.Activo
            } : null
        };
    }
}
