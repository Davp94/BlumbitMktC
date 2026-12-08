using System;

namespace BlumbitMktC.Entities;

public class Permisos
{
    public int Id { get; set; }

    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public string Subject { get; set; }
    public string Action { get; set; }
    public ICollection<Roles> Roles { get; set; } = [];
}
