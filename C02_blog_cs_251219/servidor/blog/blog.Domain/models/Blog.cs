namespace blog.Domain.Models;

public class Blog
{
    public int? Id { get; private set; }
    public int IdUsuario { get; private set; }
    public int IdCategoria { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string Contenido { get; private set; } = string.Empty;
    public string? UrlImagen { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime FechaActualizacion { get; private set; }
    public bool Activo { get; private set; }
    public Usuario? Usuario { get; set; }
    public Categoria? Categoria { get; set; }

    private Blog() { }

    public Blog(int? id, int idUsuario, int idCategoria, string titulo, string contenido,
                DateTime fechaCreacion, DateTime fechaActualizacion, bool activo, string? urlImagen = null)
    {
        Id = id;
        IdUsuario = idUsuario;
        IdCategoria = idCategoria;
        Titulo = titulo;
        Contenido = contenido;
        UrlImagen = urlImagen;
        FechaCreacion = fechaCreacion;
        FechaActualizacion = fechaActualizacion;
        Activo = activo;
    }

    public static Blog Crear(int idUsuario, int idCategoria, string titulo, string contenido, string? urlImagen = null)
    {
        ValidarTitulo(titulo);
        ValidarContenido(contenido);

        return new Blog
        {
            IdUsuario = idUsuario,
            IdCategoria = idCategoria,
            Titulo = titulo.Trim(),
            Contenido = contenido.Trim(),
            UrlImagen = urlImagen,
            Activo = true,
            FechaCreacion = DateTime.Now,
            FechaActualizacion = DateTime.Now
        };
    }

    public void Actualizar(string titulo, string contenido, int idCategoria, string? urlImagen = null)
    {
        ValidarTitulo(titulo);
        ValidarContenido(contenido);

        Titulo = titulo.Trim();
        Contenido = contenido.Trim();
        IdCategoria = idCategoria;
        UrlImagen = urlImagen;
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

    private static void ValidarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("El título no puede estar vacío");
        if (titulo.Trim().Length < 5)
            throw new ArgumentException("El título debe tener al menos 5 caracteres");
    }

    private static void ValidarContenido(string contenido)
    {
        if (string.IsNullOrWhiteSpace(contenido))
            throw new ArgumentException("El contenido no puede estar vacío");
        if (contenido.Trim().Length < 10)
            throw new ArgumentException("El contenido debe tener al menos 10 caracteres");
    }

    public void SetId(int id)
    {
        Id = id;
    }
}
