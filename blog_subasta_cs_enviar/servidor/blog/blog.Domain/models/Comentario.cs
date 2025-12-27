namespace blog.Domain.Models;

public class Comentario
{
    public int? Id { get; private set; }
    public int IdBlog { get; private set; }
    public int IdUsuario { get; private set; }
    public string Contenido { get; private set; } = string.Empty;
    public DateTime FechaCreacion { get; private set; }
    public DateTime FechaActualizacion { get; private set; }
    public bool Activo { get; private set; }
    public Usuario? Usuario { get; set; }
    public Blog? Blog { get; set; }

    private Comentario() { }

    public Comentario(int? id, int idBlog, int idUsuario, string contenido,
                      DateTime fechaCreacion, DateTime fechaActualizacion, bool activo)
    {
        Id = id;
        IdBlog = idBlog;
        IdUsuario = idUsuario;
        Contenido = contenido;
        FechaCreacion = fechaCreacion;
        FechaActualizacion = fechaActualizacion;
        Activo = activo;
    }

    public static Comentario Crear(int idBlog, int idUsuario, string contenido)
    {
        ValidarContenido(contenido);

        return new Comentario
        {
            IdBlog = idBlog,
            IdUsuario = idUsuario,
            Contenido = contenido.Trim(),
            Activo = true,
            FechaCreacion = DateTime.Now,
            FechaActualizacion = DateTime.Now
        };
    }

    public void Actualizar(string contenido)
    {
        ValidarContenido(contenido);
        Contenido = contenido.Trim();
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

    private static void ValidarContenido(string contenido)
    {
        if (string.IsNullOrWhiteSpace(contenido))
            throw new ArgumentException("El contenido del comentario no puede estar vacío");
        if (contenido.Trim().Length < 2)
            throw new ArgumentException("El comentario debe tener al menos 2 caracteres");
    }

    public void SetId(int id)
    {
        Id = id;
    }
}
