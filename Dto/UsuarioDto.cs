namespace BlumbitMktC.Dto;

public record UsuarioDto(int Id, string Name, string Email);

public record CreateUsuarioDto(string Email, string Password);

public record UpdateUsuarioDto(string Name, string Email, string Password);