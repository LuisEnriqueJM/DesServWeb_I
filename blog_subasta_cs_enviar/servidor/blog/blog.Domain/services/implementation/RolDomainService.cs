using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Exceptions;
using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Domain.Services.Interfaces;

namespace blog.Domain.Services.Implementation;

public class RolDomainService : IRolDomainService
{
    private readonly IRolRepositoryPort _rolRepositoryPort;

    public RolDomainService(IRolRepositoryPort rolRepositoryPort)
    {
        _rolRepositoryPort = rolRepositoryPort;
    }

    public async Task<RolResponse> CreateRolAsync(RolRequest request)
    {
        var rol = Rol.Crear(request.Nombre, request.Descripcion);
        var savedRol = await _rolRepositoryPort.SaveAsync(rol);
        return MapToResponse(savedRol);
    }

    public async Task<RolResponse> UpdateRolAsync(int id, RolRequest request)
    {
        var rol = await _rolRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Rol", "id", id);

        rol.Actualizar(request.Nombre, request.Descripcion);

        var updatedRol = await _rolRepositoryPort.SaveAsync(rol);
        return MapToResponse(updatedRol);
    }

    public async Task<RolResponse> GetRolByIdAsync(int id)
    {
        var rol = await _rolRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Rol", "id", id);

        return MapToResponse(rol);
    }

    public async Task<IEnumerable<RolResponse>> GetAllRolesAsync()
    {
        var roles = await _rolRepositoryPort.FindAllAsync();
        return roles.Select(MapToResponse);
    }

    public async Task<IEnumerable<RolResponse>> GetAllActiveRolesAsync()
    {
        var roles = await _rolRepositoryPort.FindAllActiveAsync();
        return roles.Select(MapToResponse);
    }

    public async Task DeleteRolAsync(int id)
    {
        if (!await _rolRepositoryPort.ExistsByIdAsync(id))
        {
            throw new ResourceNotFoundException("Rol", "id", id);
        }

        await _rolRepositoryPort.DeleteByIdAsync(id);
    }

    private static RolResponse MapToResponse(Rol rol)
    {
        return new RolResponse
        {
            Id = rol.Id ?? 0,
            Nombre = rol.Nombre,
            Descripcion = rol.Descripcion,
            FechaCreacion = rol.FechaCreacion,
            FechaActualizacion = rol.FechaActualizacion,
            Activo = rol.Activo
        };
    }
}
