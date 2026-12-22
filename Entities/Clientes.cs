using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlumbitMktC.Entities;

[Table("clientes")]
public class Clientes
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("nombre_completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [MaxLength(30)]
    [Column("nro_identificacion")]
    public string? NroIdentificacion { get; set; }

    [Column("fecha_nacimiento")]
    public DateOnly? FechaNacimiento { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("telefono")]
    public string Telefono { get; set; } = string.Empty;

    [MaxLength(150)]
    [Column("correo")]
    public string? Correo { get; set; }

    [Column("estado")]
    public bool? Estado { get; set; }
}
