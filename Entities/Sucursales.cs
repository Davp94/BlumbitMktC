using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlumbitMktC.Entities;

[Table("sucursales")]
public class Sucursales
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [Column("direccion")]
    public string Direccion { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [Column("telefono")]
    public string Telefono { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("ciudad")]
    public string Ciudad { get; set; } = string.Empty;

    public ICollection<Almacenes> Almacenes { get; set; } = new List<Almacenes>();
}
