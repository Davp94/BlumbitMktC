using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlumbitMktC.Entities;

[Table("almacenes")]
public class Almacenes
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(100)]
    [Column("codigo")]
    public string? Codigo { get; set; }

    [Column("descripcion")]
    public string? Descripcion { get; set; }

    [Required]
    [Column("sucursal_id")]
    public int SucursalId { get; set; }

    public Sucursales Sucursal { get; set; } = null!;

    [InverseProperty(nameof(AlmacenProducto.Almacen))]
    public ICollection<AlmacenProducto> AlmacenProductos { get; set; } = [];

    [InverseProperty(nameof(DetalleCompra.Almacen))]
    public ICollection<DetalleCompra> DetallesCompra { get; set; } = [];
}
