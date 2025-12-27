namespace blog.Domain.Models;

public class Parametro
{
    public int? Id { get; private set; }
    public string Categoria { get; private set; } = string.Empty;
    public string Codigo { get; private set; } = string.Empty;
    public string Valor { get; private set; } = string.Empty;
    public int Orden { get; private set; }
    public string? Descripcion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime FechaActualizacion { get; private set; }
    public bool Activo { get; private set; }

    private Parametro() { }

    public Parametro(int? id, string categoria, string codigo, string valor, int orden,
                     string? descripcion, DateTime fechaCreacion, DateTime fechaActualizacion, bool activo)
    {
        Id = id;
        Categoria = categoria;
        Codigo = codigo;
        Valor = valor;
        Orden = orden;
        Descripcion = descripcion;
        FechaCreacion = fechaCreacion;
        FechaActualizacion = fechaActualizacion;
        Activo = activo;
    }

    public static Parametro Crear(string categoria, string codigo, string valor, int orden = 0, string? descripcion = null)
    {
        if (string.IsNullOrWhiteSpace(categoria))
            throw new ArgumentException("La categoría no puede estar vacía");
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("El código no puede estar vacío");
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("El valor no puede estar vacío");

        return new Parametro
        {
            Categoria = categoria.Trim(),
            Codigo = codigo.Trim(),
            Valor = valor.Trim(),
            Orden = orden,
            Descripcion = descripcion?.Trim(),
            Activo = true,
            FechaCreacion = DateTime.Now,
            FechaActualizacion = DateTime.Now
        };
    }

    public void Actualizar(string valor, int orden, string? descripcion)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("El valor no puede estar vacío");

        Valor = valor.Trim();
        Orden = orden;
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

    public void SetId(int id)
    {
        Id = id;
    }
}
