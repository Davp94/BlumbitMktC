namespace BlumbitMktC.Dto;

public record ProveedorResponseDto(
    int Id,
    string RazonSocial,
    string? NroIdentificacion,
    string Contacto,
    string Telefono,
    string? Correo,
    string? Observaciones,
    bool? Estado);

public record CreateProveedorDto(
    string RazonSocial,
    string? NroIdentificacion,
    string Contacto,
    string Telefono,
    string? Correo,
    string? Observaciones,
    bool? Estado);

public record UpdateProveedorDto(
    string RazonSocial,
    string? NroIdentificacion,
    string Contacto,
    string Telefono,
    string? Correo,
    string? Observaciones,
    bool? Estado);
