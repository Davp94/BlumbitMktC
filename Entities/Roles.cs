using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlumbitMktC.Entities;

[Table("roles")]
public class Roles
{
    [Key]
    [Column("id")]
    public int Id { get; set;}

    [Required]
    [MaxLength(100)]
    [Column("nombre")]
    public string Nombre { get; set; }

    [Column("descripcion")]
    public string? Descripcion { get; set; }
    public ICollection<UsuarioRoles> UsuarioRoles { get; set; } = [];
    public ICollection<Permisos> Permisos { get; set; } = [];
}
