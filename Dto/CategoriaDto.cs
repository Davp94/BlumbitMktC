namespace BlumbitMktC.Dto;

public record CategoriaResponseDto(int Id, string Nombre, string? Descripcion);

public record CreateCategoriaDto(string Nombre, string? Descripcion);

public record UpdateCategoriaDto(string Nombre, string? Descripcion);
