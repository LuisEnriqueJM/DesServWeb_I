using blog.Domain.Models;

namespace blog.Domain.Services.Interfaces;

public interface IAuthDomainService
{
    Task<Usuario> ValidarCredenciales(string login, string clave);
}
