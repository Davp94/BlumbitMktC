using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Entities;

[Table("detalle_compra")]
public class DetalleCompra
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("compra_id")]
    public int CompraId { get; set; }

    [ForeignKey(nameof(CompraId))]
    [InverseProperty(nameof(Compras.DetallesCompra))]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Compras Compra { get; set; } = null!;

    [Required]
    [Column("producto_id")]
    public int ProductoId { get; set; }

    [ForeignKey(nameof(ProductoId))]
    [InverseProperty(nameof(Productos.DetallesCompra))]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Productos Producto { get; set; } = null!;

    [Required]
    [Column("almacen_id")]
    public int AlmacenId { get; set; }

    [ForeignKey(nameof(AlmacenId))]
    [InverseProperty(nameof(Almacenes.DetallesCompra))]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Almacenes Almacen { get; set; } = null!;

    [Required]
    [Column("cantidad")]
    public int Cantidad { get; set; }

    [Required]
    [Precision(12, 2)]
    [Column("precio_unitario_compra")]
    public decimal PrecioUnitarioCompra { get; set; }

    [Column("observaciones")]
    public string? Observaciones { get; set; }
}
