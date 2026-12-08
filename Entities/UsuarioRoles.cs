using System;

namespace BlumbitMktC.Entities;

public class UsuarioRoles
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuarios Usuario { get; set; } = null;

    public int RolId { get; set; }
    public Roles Rol { get; set; } = null;

    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;
}
