using blog.Domain.DTOs.Request;
using blog.Domain.DTOs.Response;
using blog.Domain.Exceptions;
using blog.Domain.Models;
using blog.Domain.Port.Out;
using blog.Domain.Services.Interfaces;

namespace blog.Domain.Services.Implementation;

public class UsuarioDomainService : IUsuarioDomainService
{
    private readonly IUsuarioRepositoryPort _usuarioRepositoryPort;

    public UsuarioDomainService(IUsuarioRepositoryPort usuarioRepositoryPort)
    {
        _usuarioRepositoryPort = usuarioRepositoryPort;
    }

    public async Task<UsuarioResponse> CreateUsuarioAsync(UsuarioRequest request)
    {
        var usuario = Usuario.Crear(request.Nombre, request.Login, request.Clave);

        // Establecer documento si viene en el request
        if (!string.IsNullOrWhiteSpace(request.Documento) ||
            !string.IsNullOrWhiteSpace(request.DocumentoNumero))
        {
            usuario.SetDocumento(request.Documento, request.DocumentoNumero);
        }

        // Si vienen campos opcionales, actualizarlos
        if (!string.IsNullOrWhiteSpace(request.Direccion) ||
            !string.IsNullOrWhiteSpace(request.Telefono) ||
            !string.IsNullOrWhiteSpace(request.Email))
        {
            usuario.Actualizar(request.Nombre, request.Direccion, request.Telefono, request.Email);
        }

        var savedUsuario = await _usuarioRepositoryPort.SaveAsync(usuario);

        // Asignar roles si se proporcionaron
        if (request.RoleIds != null && request.RoleIds.Any())
        {
            await _usuarioRepositoryPort.UpdateUsuarioRolesAsync(savedUsuario.Id!.Value, request.RoleIds);
        }

        // Recargar el usuario con los roles asignados
        savedUsuario = await _usuarioRepositoryPort.FindByIdAsync(savedUsuario.Id!.Value)
            ?? throw new ResourceNotFoundException("Usuario", "id", savedUsuario.Id!.Value);

        return MapToResponse(savedUsuario);
    }

    public async Task<UsuarioResponse> UpdateUsuarioAsync(int id, UsuarioUpdateRequest request)
    {
        var usuario = await _usuarioRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Usuario", "id", id);

        // Actualizar documento si viene en el request
        if (!string.IsNullOrWhiteSpace(request.Documento) ||
            !string.IsNullOrWhiteSpace(request.DocumentoNumero))
        {
            usuario.SetDocumento(request.Documento, request.DocumentoNumero);
        }

        usuario.Actualizar(request.Nombre, request.Direccion, request.Telefono, request.Email);

        // Actualizar clave solo si se proporciona una nueva
        if (!string.IsNullOrWhiteSpace(request.Clave))
        {
            usuario.SetClave(request.Clave);
        }

        var updatedUsuario = await _usuarioRepositoryPort.SaveAsync(usuario);

        // Asignar roles si se proporcionaron
        if (request.RoleIds != null && request.RoleIds.Any())
        {
            await _usuarioRepositoryPort.UpdateUsuarioRolesAsync(id, request.RoleIds);
        }

        // Recargar el usuario con los roles asignados
        updatedUsuario = await _usuarioRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Usuario", "id", id);

        return MapToResponse(updatedUsuario);
    }

    public async Task<UsuarioResponse> GetUsuarioByIdAsync(int id)
    {
        var usuario = await _usuarioRepositoryPort.FindByIdAsync(id)
            ?? throw new ResourceNotFoundException("Usuario", "id", id);

        return MapToResponse(usuario);
    }

    public async Task<IEnumerable<UsuarioResponse>> GetAllUsuariosAsync()
    {
        var usuarios = await _usuarioRepositoryPort.FindAllAsync();
        return usuarios.Select(MapToResponse);
    }

    public async Task<IEnumerable<UsuarioResponse>> GetAllActiveUsuariosAsync()
    {
        var usuarios = await _usuarioRepositoryPort.FindAllActiveAsync();
        return usuarios.Select(MapToResponse);
    }

    public async Task DeleteUsuarioAsync(int id)
    {
        if (!await _usuarioRepositoryPort.ExistsByIdAsync(id))
        {
            throw new ResourceNotFoundException("Usuario", "id", id);
        }

        await _usuarioRepositoryPort.DeleteByIdAsync(id);
    }

    private static UsuarioResponse MapToResponse(Usuario usuario)
    {
        return new UsuarioResponse
        {
            Id = usuario.Id ?? 0,
            Nombre = usuario.Nombre,
            Documento = usuario.Documento,
            DocumentoNumero = usuario.DocumentoNumero,
            Direccion = usuario.Direccion,
            Telefono = usuario.Telefono,
            Email = usuario.Email,
            Login = usuario.Login,
            FechaCreacion = usuario.FechaCreacion,
            FechaActualizacion = usuario.FechaActualizacion,
            Activo = usuario.Activo,
            Roles = usuario.Roles?.Select(r => new RolResponse
            {
                Id = r.Id ?? 0,
                Nombre = r.Nombre,
                Descripcion = r.Descripcion,
                FechaCreacion = r.FechaCreacion,
                FechaActualizacion = r.FechaActualizacion,
                Activo = r.Activo
            }).ToList() ?? new List<RolResponse>()
        };
    }
}