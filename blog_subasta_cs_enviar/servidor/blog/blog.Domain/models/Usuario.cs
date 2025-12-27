namespace blog.Domain.Models;

public class Usuario
{
    public int? Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string? Documento { get; private set; }
    public string? DocumentoNumero { get; private set; }
    public string? Direccion { get; private set; }
    public string? Telefono { get; private set; }
    public string? Email { get; private set; }
    public string? Login { get; private set; }
    public string? Clave { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime FechaActualizacion { get; private set; }
    public bool Activo { get; private set; }
    public List<Rol> Roles { get; set; } = new();

    private Usuario() { }

    public Usuario(int? id, string nombre, string? documento, string? documentoNumero,
                   string? direccion, string? telefono, string? email, string? login,
                   string? clave, DateTime fechaCreacion, DateTime fechaActualizacion, bool activo)
    {
        Id = id;
        Nombre = nombre;
        Documento = documento;
        DocumentoNumero = documentoNumero;
        Direccion = direccion;
        Telefono = telefono;
        Email = email;
        Login = login;
        Clave = clave;
        FechaCreacion = fechaCreacion;
        FechaActualizacion = fechaActualizacion;
        Activo = activo;
    }

    public static Usuario Crear(string nombre, string login, string clave)
    {
        ValidarNombre(nombre);
        ValidarLogin(login);
        ValidarClave(clave);

        return new Usuario
        {
            Nombre = nombre.Trim(),
            Login = login.Trim(),
            Clave = clave, // hashing left to infrastructure
            Activo = true,
            FechaCreacion = DateTime.Now,
            FechaActualizacion = DateTime.Now
        };
    }

    public void Actualizar(string nombre, string? direccion, string? telefono, string? email)
    {
        ValidarNombre(nombre);
        if (email != null) ValidarEmail(email);

        Nombre = nombre.Trim();
        Direccion = direccion?.Trim();
        Telefono = telefono?.Trim();
        Email = email?.Trim();
        FechaActualizacion = DateTime.Now;
    }

    public void SetClave(string nuevaClave)
    {
        ValidarClave(nuevaClave);
        Clave = nuevaClave; // hashing done elsewhere
        FechaActualizacion = DateTime.Now;
    }

    public void Desactivar()
    {
        Activo = false;
        FechaActualizacion = DateTime.Now;
    }

    public void Activar()
    {
        Activo = true;
        FechaActualizacion = DateTime.Now;
    }

    public void SetDocumento(string? documento, string? documentoNumero)
    {
        Documento = documento?.Trim();
        DocumentoNumero = documentoNumero?.Trim();
        FechaActualizacion = DateTime.Now;
    }

    private static void ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del usuario no puede estar vacío");
        if (nombre.Trim().Length < 2)
            throw new ArgumentException("El nombre del usuario debe tener al menos 2 caracteres");
    }

    private static void ValidarLogin(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("El login no puede estar vacío");
        if (login.Trim().Length < 3)
            throw new ArgumentException("El login debe tener al menos 3 caracteres");
    }

    private static void ValidarClave(string clave)
    {
        if (string.IsNullOrWhiteSpace(clave) || clave.Length < 6)
            throw new ArgumentException("La clave debe tener al menos 6 caracteres");
    }

    private static void ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Email inválido");
    }

    public void SetId(int id)
    {
        Id = id;
    }
}
