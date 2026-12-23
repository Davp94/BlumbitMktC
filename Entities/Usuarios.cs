using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlumbitMktC.Entities;

public class Usuarios
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Email { get; set; }

    public string Password { get; set; }

    public ICollection<UsuarioRoles> UsuarioRoles { get; set; } = [];

    [InverseProperty(nameof(global::BlumbitMktC.Entities.Compras.Usuario))]
    public ICollection<Compras> Compras { get; set; } = [];
}
