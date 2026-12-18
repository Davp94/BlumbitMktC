using System;
using BlumbitMktC.Common.Dto;
using BlumbitMktC.Dto.Producto;
using BlumbitMktC.Mappers;
using BlumbitMktC.Repository;

namespace BlumbitMktC.Services;

public class ProductoService(IProductoRepository productoRepository) : IProductoService
{

    private readonly IProductoRepository _productoRepository = productoRepository;
    public async Task<PageResult<ProductoDto>> GetProductosPaged(PageRequest request)
    {
        var normalizedRequest = NormalizeRequest(request);
        var (items, totalCount) = await _productoRepository.GetProductosPaged(normalizedRequest);
        return new PageResult<ProductoDto>
        {
            Items = items.Select(ProductosMapper.ToResponseDto).ToList(),
            TotalCount = totalCount,
            PageNumber = normalizedRequest.PageNumber,
            PageSize = normalizedRequest.PageSize
        };
    }

    private static PageRequest NormalizeRequest(PageRequest request)
    {
        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 
            ? 10
            : Math.Min(request.PageSize, 100);
        
        return request with
        {
          PageNumber = pageNumber,
          PageSize = pageSize,
          SortOrder = string.IsNullOrWhiteSpace(request.SortOrder) ? "asc"
            : request.SortOrder.Trim()
        };
    }
}
