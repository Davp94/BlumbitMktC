namespace BlumbitMktC.Dto;

public record RolResponseDto(int Id, string Nombre, string Descripcion, List<int> PermisoIds);

public record CreateRolDto(string Nombre,  string Descripcion,List<int> PermisosIds);

public record UpdateRolDto(string Nombre, string Descripcion, List<int> PermisosIds);

