using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Entities;

[Table("compras")]
[Index(nameof(Codigo), IsUnique = true, Name = "compras_codigo_key")]
public class Compras
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("codigo")]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [Column("fecha", TypeName = "timestamp without time zone")]
    public DateTime Fecha { get; set; }

    [Required]
    [Column("proveedor_id")]
    public int ProveedorId { get; set; }

    [ForeignKey(nameof(ProveedorId))]
    [InverseProperty(nameof(Proveedores.Compras))]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Proveedores Proveedor { get; set; } = null!;

    [Required]
    [Column("user_id")]
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    [InverseProperty(nameof(Usuarios.Compras))]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Usuarios Usuario { get; set; } = null!;

    [Precision(12, 2)]
    [Column("descuento_total")]
    public decimal? DescuentoTotal { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("estado")]
    public string Estado { get; set; } = string.Empty;

    [Column("detalle")]
    public string? Detalle { get; set; }

    [Column("observaciones")]
    public string? Observaciones { get; set; }

    [InverseProperty(nameof(DetalleCompra.Compra))]
    public ICollection<DetalleCompra> DetallesCompra { get; set; } = [];
}
