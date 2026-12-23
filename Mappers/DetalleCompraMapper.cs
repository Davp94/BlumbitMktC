using BlumbitMktC.Dto;
using BlumbitMktC.Entities;

namespace BlumbitMktC.Mappers;

public static class DetalleCompraMapper
{
    public static DetalleCompraResponseDto ToResponseDto(DetalleCompra detalle) =>
        new(
            detalle.Id,
            detalle.CompraId,
            detalle.ProductoId,
            detalle.AlmacenId,
            detalle.Cantidad,
            detalle.PrecioUnitarioCompra,
            detalle.Observaciones);

    public static DetalleCompra ToEntity(CreateDetalleCompraDto dto, Compras compra) =>
        new()
        {
            Compra = compra,
            ProductoId = dto.ProductoId,
            AlmacenId = dto.AlmacenId,
            Cantidad = dto.Cantidad,
            PrecioUnitarioCompra = dto.PrecioUnitarioCompra,
            Observaciones = dto.Observaciones
        };
}
