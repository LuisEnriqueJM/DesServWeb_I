namespace blog.Domain.Models;

public class Like
{
    public int? Id { get; private set; }
    public int IdUsuario { get; private set; }
    public int? IdBlog { get; private set; }
    public int? IdComentario { get; private set; }
    public string Tipo { get; private set; } = string.Empty;
    public DateTime FechaCreacion { get; private set; }
    public DateTime FechaActualizacion { get; private set; }
    public bool Activo { get; private set; }

    private Like() { }

    public Like(int? id, int idUsuario, int? idBlog, int? idComentario, string tipo,
                DateTime fechaCreacion, DateTime fechaActualizacion, bool activo)
    {
        Id = id;
        IdUsuario = idUsuario;
        IdBlog = idBlog;
        IdComentario = idComentario;
        Tipo = tipo;
        FechaCreacion = fechaCreacion;
        FechaActualizacion = fechaActualizacion;
        Activo = activo;
    }

    public static Like Crear(int idUsuario, int? idBlog, int? idComentario, string tipo)
    {
        ValidarTipo(tipo);
        if (idBlog == null && idComentario == null)
            throw new ArgumentException("Debe especificarse IdBlog o IdComentario");

        return new Like
        {
            IdUsuario = idUsuario,
            IdBlog = idBlog,
            IdComentario = idComentario,
            Tipo = tipo.Trim(),
            Activo = true,
            FechaCreacion = DateTime.Now,
            FechaActualizacion = DateTime.Now
        };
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

    private static void ValidarTipo(string tipo)
    {
        if (string.IsNullOrWhiteSpace(tipo))
            throw new ArgumentException("El tipo de like no puede estar vacío");
        if (tipo.Trim().Length > 20)
            throw new ArgumentException("El tipo no puede exceder 20 caracteres");
    }

    public void SetId(int id)
    {
        Id = id;
    }
}
