using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlumbitMktC.Entities;

[Table("proveedores")]
public class Proveedores
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("razon_social")]
    public string RazonSocial { get; set; } = string.Empty;

    [MaxLength(30)]
    [Column("nro_identificacion")]
    public string? NroIdentificacion { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("contacto")]
    public string Contacto { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [Column("telefono")]
    public string Telefono { get; set; } = string.Empty;

    [MaxLength(150)]
    [Column("correo")]
    public string? Correo { get; set; }

    [Column("observaciones")]
    public string? Observaciones { get; set; }

    [Column("estado")]
    public bool? Estado { get; set; }

    [InverseProperty(nameof(global::BlumbitMktC.Entities.Compras.Proveedor))]
    public ICollection<Compras> Compras { get; set; } = [];
}
