namespace BlumbitMktC.Dto;

public record UsuarioDto(int Id, string Name, string Email, int[] RolIds);

public record CreateUsuarioDto(string Email, string Password, int[] RolIds);

public record UpdateUsuarioDto(string Name, string Email, string Password, int[] RolIds);