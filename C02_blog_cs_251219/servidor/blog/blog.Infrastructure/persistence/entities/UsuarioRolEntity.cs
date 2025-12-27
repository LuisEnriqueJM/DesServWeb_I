using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace blog.Infrastructure.Persistence.Entities;

[Table("usuarios_roles")]
public class UsuarioRolEntity
{
    [Column("usuario_id")]
    public int IdUsuario { get; set; }

    [Column("rol_id")]
    public int IdRol { get; set; }

    public virtual UsuarioEntity Usuario { get; set; } = null!;
    public virtual RolEntity Rol { get; set; } = null!;
}
