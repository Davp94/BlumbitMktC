namespace BlumbitMktC.Dto;

public record DetalleCompraResponseDto(
    int Id,
    int CompraId,
    int ProductoId,
    int AlmacenId,
    int Cantidad,
    decimal PrecioUnitarioCompra,
    string? Observaciones);

public record CreateDetalleCompraDto(
    int ProductoId,
    int AlmacenId,
    int Cantidad,
    decimal PrecioUnitarioCompra,
    string? Observaciones);
