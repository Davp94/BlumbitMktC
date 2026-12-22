namespace BlumbitMktC.Dto;

public record ClienteResponseDto(
    int Id,
    string NombreCompleto,
    string? NroIdentificacion,
    DateOnly? FechaNacimiento,
    string Telefono,
    string? Correo,
    bool? Estado);

public record CreateClienteDto(
    string NombreCompleto,
    string? NroIdentificacion,
    DateOnly? FechaNacimiento,
    string Telefono,
    string? Correo,
    bool? Estado);

public record UpdateClienteDto(
    string NombreCompleto,
    string? NroIdentificacion,
    DateOnly? FechaNacimiento,
    string Telefono,
    string? Correo,
    bool? Estado);
