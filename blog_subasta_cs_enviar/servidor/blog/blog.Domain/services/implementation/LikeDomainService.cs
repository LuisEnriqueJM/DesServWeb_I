using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Exceptions;
using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Domain.Services.Interfaces;

namespace blog.Domain.Services.Implementation;

public class LikeDomainService : ILikeDomainService
{
    private readonly ILikeRepositoryPort _likeRepositoryPort;

    public LikeDomainService(ILikeRepositoryPort likeRepositoryPort)
    {
        _likeRepositoryPort = likeRepositoryPort;
    }

    public async Task<LikeResponse> CreateLikeAsync(LikeRequest request)
    {
        var like = Like.Crear(request.IdUsuario, request.IdBlog, request.IdComentario, request.Tipo);
        var savedLike = await _likeRepositoryPort.SaveAsync(like);
        return MapToResponse(savedLike);
    }

    public async Task<LikeResponse> UpdateLikeAsync(int id, LikeRequest request)
    {
        var like = await _likeRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Like", "id", id);

        // Like no tiene método Actualizar para cambiar datos, solo activar/desactivar
        // Por lo tanto, este método podría recrear el like o lanzar excepción
        throw new NotSupportedException("Los likes no se pueden actualizar. Elimine y cree uno nuevo si es necesario.");
    }

    public async Task<LikeResponse> GetLikeByIdAsync(int id)
    {
        var like = await _likeRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Like", "id", id);

        return MapToResponse(like);
    }

    public async Task<IEnumerable<LikeResponse>> GetAllLikesAsync()
    {
        var likes = await _likeRepositoryPort.FindAllAsync();
        return likes.Select(MapToResponse);
    }

    public async Task<IEnumerable<LikeResponse>> GetAllActiveLikesAsync()
    {
        var likes = await _likeRepositoryPort.FindAllActiveAsync();
        return likes.Select(MapToResponse);
    }

    public async Task DeleteLikeAsync(int id)
    {
        if (!await _likeRepositoryPort.ExistsByIdAsync(id))
        {
            throw new ResourceNotFoundException("Like", "id", id);
        }

        await _likeRepositoryPort.DeleteByIdAsync(id);
    }

    public async Task<IEnumerable<LikeResponse>> GetLikesByBlogIdAsync(int blogId)
    {
        var likes = await _likeRepositoryPort.FindByBlogIdAsync(blogId);
        return likes.Select(MapToResponse);
    }

    public async Task<IEnumerable<LikeResponse>> GetLikesByComentarioIdAsync(int comentarioId)
    {
        var likes = await _likeRepositoryPort.FindByComentarioIdAsync(comentarioId);
        return likes.Select(MapToResponse);
    }

    public async Task<IEnumerable<LikeResponse>> GetLikesByUsuarioIdAsync(int usuarioId)
    {
        var likes = await _likeRepositoryPort.FindByUsuarioIdAsync(usuarioId);
        return likes.Select(MapToResponse);
    }

    public async Task<int> CountLikesByBlogIdAsync(int blogId)
    {
        return await _likeRepositoryPort.CountByBlogIdAsync(blogId);
    }

    public async Task<int> CountLikesByComentarioIdAsync(int comentarioId)
    {
        return await _likeRepositoryPort.CountByComentarioIdAsync(comentarioId);
    }

    public async Task<bool> HasUserLikedBlogAsync(int blogId, int usuarioId)
    {
        return await _likeRepositoryPort.ExistsByBlogAndUsuarioAsync(blogId, usuarioId);
    }

    public async Task<bool> HasUserLikedComentarioAsync(int comentarioId, int usuarioId)
    {
        return await _likeRepositoryPort.ExistsByComentarioAndUsuarioAsync(comentarioId, usuarioId);
    }

    public async Task<LikeResponse> ToggleLikeAsync(LikeRequest request)
    {
        // Si es un like de blog
        if (request.IdBlog.HasValue)
        {
            var existingLike = await _likeRepositoryPort.FindByBlogAndUsuarioAsync(request.IdBlog.Value, request.IdUsuario);
            if (existingLike != null)
            {
                // Si ya existe, lo eliminamos (quitar like)
                await _likeRepositoryPort.DeleteByIdAsync(existingLike.Id!.Value);
                return MapToResponse(existingLike);
            }
            else
            {
                // Si no existe, lo creamos (dar like)
                var like = Like.Crear(request.IdUsuario, request.IdBlog, null, "blog");
                var savedLike = await _likeRepositoryPort.SaveAsync(like);
                return MapToResponse(savedLike);
            }
        }
        // Si es un like de comentario
        else if (request.IdComentario.HasValue)
        {
            var existingLike = await _likeRepositoryPort.FindByComentarioAndUsuarioAsync(request.IdComentario.Value, request.IdUsuario);
            if (existingLike != null)
            {
                // Si ya existe, lo eliminamos (quitar like)
                await _likeRepositoryPort.DeleteByIdAsync(existingLike.Id!.Value);
                return MapToResponse(existingLike);
            }
            else
            {
                // Si no existe, lo creamos (dar like)
                var like = Like.Crear(request.IdUsuario, null, request.IdComentario, "comentario");
                var savedLike = await _likeRepositoryPort.SaveAsync(like);
                return MapToResponse(savedLike);
            }
        }
        else
        {
            throw new ArgumentException("Debe proporcionar IdBlog o IdComentario");
        }
    }

    private static LikeResponse MapToResponse(Like like)
    {
        return new LikeResponse
        {
            Id = like.Id ?? 0,
            IdUsuario = like.IdUsuario,
            IdBlog = like.IdBlog,
            IdComentario = like.IdComentario,
            Tipo = like.Tipo,
            FechaCreacion = like.FechaCreacion,
            FechaActualizacion = like.FechaActualizacion,
            Activo = like.Activo
        };
    }
}
