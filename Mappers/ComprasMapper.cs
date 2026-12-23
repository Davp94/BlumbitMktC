using BlumbitMktC.Dto;
using BlumbitMktC.Entities;

namespace BlumbitMktC.Mappers;

public static class ComprasMapper
{
    public static CompraResponseDto ToResponseDto(Compras compra) =>
        new(
            compra.Id,
            compra.Codigo,
            compra.Fecha.ToString(),
            compra.ProveedorId,
            compra.UserId,
            compra.DescuentoTotal,
            compra.Estado,
            compra.Detalle,
            compra.Observaciones,
            compra.DetallesCompra.Select(DetalleCompraMapper.ToResponseDto).ToList());

    public static Compras ToEntity(CreateCompraDto dto)
    {
        var compra = new Compras
        {
            ProveedorId = dto.ProveedorId,
            UserId = dto.UserId,
            DescuentoTotal = dto.DescuentoTotal,
            Detalle = dto.Detalle,
            Observaciones = dto.Observaciones
        };

        compra.DetallesCompra = dto.Detalles
            .Select(detalle => DetalleCompraMapper.ToEntity(detalle, compra))
            .ToList();

        return compra;
    }
}
