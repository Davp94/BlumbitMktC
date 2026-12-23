namespace BlumbitMktC.Dto;

public record CompraResponseDto(
    int Id,
    string Codigo,
    string Fecha,
    int ProveedorId,
    int UserId,
    decimal? DescuentoTotal,
    string Estado,
    string? Detalle,
    string? Observaciones,
    IReadOnlyList<DetalleCompraResponseDto> Detalles);

public record CreateCompraDto(
    int ProveedorId,
    int UserId,
    decimal? DescuentoTotal,
    string? Detalle,
    string? Observaciones,
    IReadOnlyList<CreateDetalleCompraDto> Detalles);
