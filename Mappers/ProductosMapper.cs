using System;
using BlumbitMktC.Dto.Producto;
using BlumbitMktC.Entities;

namespace BlumbitMktC.Mappers;

public static class ProductosMapper
{
    public static ProductoDto ToResponseDto(Productos producto)
    {
        return new ProductoDto(
            producto.Id,
            producto.Nombre,
            producto.Descripcion ?? string.Empty,
            producto.CodigoBarra ?? string.Empty,
            producto.UnidadMedida ?? string.Empty,
            producto.Marca ?? string.Empty,
            producto.CategoriaId,
            string.Empty,
            producto.PrecioVentaActual,
            producto.StockMinimo ?? 0,
            producto.Imagen ?? string.Empty,
            producto.Estado,
            producto.FechaRegistro
        );
    }
}
