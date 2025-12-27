using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace blog.Infrastructure.Persistence.Entities;

[Table("blog_tags")]
public class BlogTagEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("id_blog")]
    public int IdBlog { get; set; }

    [Required]
    [Column("id_tag")]
    public int IdTag { get; set; }

    public virtual BlogEntity Blog { get; set; } = null!;
    public virtual TagEntity Tag { get; set; } = null!;
}
