using System;
using BlumbitMktC.Dto;

namespace BlumbitMktC.Services;

public interface IComprasService
{
    Task<IEnumerable<CompraResponseDto>> FindAllCompras();
    Task<CompraResponseDto> FindCompraById(int id);
    Task<CompraResponseDto> CreateCompra(CreateCompraDto createCompraDto);
    Task AnularCompra(int id);
    Task<byte[]> GenerateComprasReportPdf(int id);
}
