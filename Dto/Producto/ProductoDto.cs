using System;

namespace BlumbitMktC.Dto.Producto;

public record ProductoDto
(
    int Id,
    string Nombre,
    string Descripcion,
    string CodigoBarra,
    string UnidadMedida,
    string Marca,
    int CategoriaId,
    string CategoriaNombre,
    decimal PrecioVentaActual,
    int StockMinimo,
    string Imagen,
    bool Estado,
    DateOnly FechaRegistro
);
