namespace blog.Domain.Models;

public class Categoria
{
    // Propiedades - solo lectura pública
    public int? Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime FechaActualizacion { get; private set; }
    public bool Activo { get; private set; }

    // Constructor privado - solo se accede mediante factory methods
    private Categoria()
    {
    }

    // Constructor completo - solo para uso interno (ej: desde mappers/repositorio)
    public Categoria(int? id, string nombre, string? descripcion, DateTime fechaCreacion,
                     DateTime fechaActualizacion, bool activo)
    {
        Id = id;
        Nombre = nombre;
        Descripcion = descripcion;
        FechaCreacion = fechaCreacion;
        FechaActualizacion = fechaActualizacion;
        Activo = activo;
    }

    // ========== Factory Methods (métodos estáticos para crear instancias) ==========

    /// <summary>
    /// Crea una nueva categoría con validaciones de negocio
    /// </summary>
    /// <param name="nombre">Nombre de la categoría</param>
    /// <param name="descripcion">Descripción de la categoría</param>
    /// <returns>Nueva instancia de Categoria</returns>
    public static Categoria Crear(string nombre, string? descripcion)
    {
        ValidarNombre(nombre);
        ValidarDescripcion(descripcion);

        return new Categoria
        {
            Nombre = nombre.Trim(),
            Descripcion = descripcion?.Trim(),
            Activo = true,
            FechaCreacion = DateTime.Now,
            FechaActualizacion = DateTime.Now
        };
    }

    // ========== Métodos de comportamiento (en lugar de setters públicos) ==========

    /// <summary>
    /// Actualiza los datos de la categoría
    /// </summary>
    /// <param name="nombre">Nuevo nombre</param>
    /// <param name="descripcion">Nueva descripción</param>
    public void Actualizar(string nombre, string? descripcion)
    {
        ValidarNombre(nombre);
        ValidarDescripcion(descripcion);

        Nombre = nombre.Trim();
        Descripcion = descripcion?.Trim();
        FechaActualizacion = DateTime.Now;
    }

    /// <summary>
    /// Desactiva la categoría (soft delete)
    /// </summary>
    public void Desactivar()
    {
        Activo = false;
        FechaActualizacion = DateTime.Now;
    }

    /// <summary>
    /// Activa la categoría
    /// </summary>
    public void Activar()
    {
        Activo = true;
        FechaActualizacion = DateTime.Now;
    }

    // ========== Validaciones privadas ==========

    private static void ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre de la categoría no puede estar vacío");
        }
        if (nombre.Trim().Length < 3)
        {
            throw new ArgumentException("El nombre de la categoría debe tener al menos 3 caracteres");
        }
        if (nombre.Trim().Length > 50)
        {
            throw new ArgumentException("El nombre de la categoría no puede exceder 50 caracteres");
        }
    }

    private static void ValidarDescripcion(string? descripcion)
    {
        if (descripcion != null && descripcion.Trim().Length > 255)
        {
            throw new ArgumentException("La descripción no puede exceder 255 caracteres");
        }
    }

    // ========== Setter especial solo para EF/ORM ==========
    // EF requiere este setter para la generación del ID
    public void SetId(int id)
    {
        Id = id;
    }
}
