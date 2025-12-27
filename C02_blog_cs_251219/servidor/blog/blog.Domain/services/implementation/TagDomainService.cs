using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Exceptions;
using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Domain.Services.Interfaces;

namespace blog.Domain.Services.Implementation;

public class TagDomainService : ITagDomainService
{
    private readonly ITagRepositoryPort _tagRepositoryPort;

    public TagDomainService(ITagRepositoryPort tagRepositoryPort)
    {
        _tagRepositoryPort = tagRepositoryPort;
    }

    public async Task<TagResponse> CreateTagAsync(TagRequest request)
    {
        var tag = Tag.Crear(request.Nombre, request.Descripcion);
        var savedTag = await _tagRepositoryPort.SaveAsync(tag);
        return MapToResponse(savedTag);
    }

    public async Task<TagResponse> UpdateTagAsync(int id, TagRequest request)
    {
        var tag = await _tagRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Tag", "id", id);

        tag.Actualizar(request.Nombre, request.Descripcion);

        var updatedTag = await _tagRepositoryPort.SaveAsync(tag);
        return MapToResponse(updatedTag);
    }

    public async Task<TagResponse> GetTagByIdAsync(int id)
    {
        var tag = await _tagRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Tag", "id", id);

        return MapToResponse(tag);
    }

    public async Task<IEnumerable<TagResponse>> GetAllTagsAsync()
    {
        var tags = await _tagRepositoryPort.FindAllAsync();
        return tags.Select(MapToResponse);
    }

    public async Task<IEnumerable<TagResponse>> GetAllActiveTagsAsync()
    {
        var tags = await _tagRepositoryPort.FindAllActiveAsync();
        return tags.Select(MapToResponse);
    }

    public async Task DeleteTagAsync(int id)
    {
        if (!await _tagRepositoryPort.ExistsByIdAsync(id))
        {
            throw new ResourceNotFoundException("Tag", "id", id);
        }

        await _tagRepositoryPort.DeleteByIdAsync(id);
    }

    private static TagResponse MapToResponse(Tag tag)
    {
        return new TagResponse
        {
            Id = tag.Id ?? 0,
            Nombre = tag.Nombre,
            Descripcion = tag.Descripcion,
            FechaCreacion = tag.FechaCreacion,
            FechaActualizacion = tag.FechaActualizacion,
            Activo = tag.Activo
        };
    }
}
