using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Entities;

[Table("almacen_producto")]
[Index(nameof(AlmacenId), nameof(ProductoId), IsUnique = true, Name = "unq_almacen_producto")]
public class AlmacenProducto
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("cantidad_actual")]
    public int CantidadActual { get; set; }

    [Required]
    [Column("fecha_actualizacion", TypeName = "date")]
    public DateOnly FechaActualizacion { get; set; }

    [Required]
    [Column("almacen_id")]
    public int AlmacenId { get; set; }

    [ForeignKey(nameof(AlmacenId))]
    [InverseProperty(nameof(Almacenes.AlmacenProductos))]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Almacenes Almacen { get; set; } = null!;

    [Required]
    [Column("producto_id")]
    public int ProductoId { get; set; }

    [ForeignKey(nameof(ProductoId))]
    [InverseProperty(nameof(Productos.AlmacenProductos))]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Productos Producto { get; set; } = null!;
}
