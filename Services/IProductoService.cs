using System;
using BlumbitMktC.Common.Dto;
using BlumbitMktC.Dto.Producto;

namespace BlumbitMktC.Services;

public interface IProductoService
{
    Task<PageResult<ProductoDto>> GetProductosPaged(
        PageRequest request
    );
}
