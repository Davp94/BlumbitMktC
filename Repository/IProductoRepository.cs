using System;
using BlumbitMktC.Common.Dto;
using BlumbitMktC.Entities;

namespace BlumbitMktC.Repository;

public interface IProductoRepository
{
    Task<(List<Productos>, int TotalCount)> GetProductosPaged(PageRequest request);
}
