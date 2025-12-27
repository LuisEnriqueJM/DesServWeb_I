namespace blog.Domain.Models;

public class Rol
{
    public int? Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime FechaActualizacion { get; private set; }
    public bool Activo { get; private set; }

    private Rol() { }

    public Rol(int? id, string nombre, string? descripcion, DateTime fechaCreacion,
               DateTime fechaActualizacion, bool activo)
    {
        Id = id;
        Nombre = nombre;
        Descripcion = descripcion;
        FechaCreacion = fechaCreacion;
        FechaActualizacion = fechaActualizacion;
        Activo = activo;
    }

    public static Rol Crear(string nombre, string? descripcion)
    {
        ValidarNombre(nombre);
        ValidarDescripcion(descripcion);

        return new Rol
        {
            Nombre = nombre.Trim(),
            Descripcion = descripcion?.Trim(),
            Activo = true,
            FechaCreacion = DateTime.Now,
            FechaActualizacion = DateTime.Now
        };
    }

    public void Actualizar(string nombre, string? descripcion)
    {
        ValidarNombre(nombre);
        ValidarDescripcion(descripcion);

        Nombre = nombre.Trim();
        Descripcion = descripcion?.Trim();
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

    private static void ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del rol no puede estar vacío");
        if (nombre.Trim().Length < 3)
            throw new ArgumentException("El nombre del rol debe tener al menos 3 caracteres");
        if (nombre.Trim().Length > 50)
            throw new ArgumentException("El nombre del rol no puede exceder 50 caracteres");
    }

    private static void ValidarDescripcion(string? descripcion)
    {
        if (descripcion != null && descripcion.Trim().Length > 255)
            throw new ArgumentException("La descripción no puede exceder 255 caracteres");
    }

    public void SetId(int id)
    {
        Id = id;
    }
}
