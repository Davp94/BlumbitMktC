namespace BlumbitMktC.Dto;

public record SucursalResponseDto(int Id, string Nombre, string Direccion, string Telefono, string Ciudad);

public record CreateSucursalDto(string Nombre, string Direccion, string Telefono, string Ciudad);

public record UpdateSucursalDto(string Nombre, string Direccion, string Telefono, string Ciudad);
