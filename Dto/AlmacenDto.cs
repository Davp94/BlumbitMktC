namespace BlumbitMktC.Dto;

public record AlmacenResponseDto(int Id, string Nombre, string? Codigo, string? Descripcion, int SucursalId);

public record CreateAlmacenDto(string Nombre, string? Codigo, string? Descripcion, int SucursalId);

public record UpdateAlmacenDto(string Nombre, string? Codigo, string? Descripcion, int SucursalId);
