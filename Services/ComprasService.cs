using System;
using BlumbitMktC.Data;
using BlumbitMktC.Dto;
using BlumbitMktC.Exceptions;
using BlumbitMktC.Mappers;
using BlumbitMktC.Repository;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BlumbitMktC.Services;

public class ComprasService(
    ComprasRepository comprasRepository,
    AlmacenProductoRepository almacenProductoRepository,
    AppDbContext appDbContext) : IComprasService
{
    private readonly ComprasRepository _compraRepository = comprasRepository;
    private readonly AlmacenProductoRepository _almacenProductoRepository = almacenProductoRepository;
    private readonly AppDbContext _context = appDbContext;

    private const string EstadoRegistrada = "REGISTRADA";
    private const string EstadoAnulada = "ANULADA";

    public async Task<IEnumerable<CompraResponseDto>> FindAllCompras() =>
        (await _compraRepository.GetAll()).Select(ComprasMapper.ToResponseDto);

    public async Task<CompraResponseDto> FindCompraById(int id)
    {
        var compra = await _compraRepository.GetById(id)
            ?? throw new NotFoundException("Compra", id);
        return ComprasMapper.ToResponseDto(compra);
    }

    public async Task<CompraResponseDto> CreateCompra(CreateCompraDto createCompraDto)
    {
        if (createCompraDto.Detalles is null || createCompraDto.Detalles.Count == 0)
        {
            throw new BusinessRuleException("La compra debe incluir al menos un detalle.", "empty_purchase_details");
        }

        await EnsureRelatedRecordsExist(createCompraDto);

        var subtotal = createCompraDto.Detalles.Sum(detalle =>
            (decimal)detalle.Cantidad * detalle.PrecioUnitarioCompra);
        if ((createCompraDto.DescuentoTotal ?? 0m) > subtotal)
        {
            throw new BusinessRuleException(
                "El descuento total no puede superar el subtotal de la compra.",
                "discount_exceeds_subtotal");
        }

        var groups = GroupDetails(createCompraDto.Detalles);
        var today = DateOnly.FromDateTime(DateTime.Today);

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var compra = ComprasMapper.ToEntity(createCompraDto);
        compra.Id = await _compraRepository.GetNextId();
        compra.Codigo = $"COMP-{compra.Id:D6}";
        compra.Fecha = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
        compra.Estado = EstadoRegistrada;

        await _compraRepository.Create(compra);

        foreach (var group in groups)
        {
            await _almacenProductoRepository.AddQuantity(
                group.AlmacenId,
                group.ProductoId,
                group.Cantidad,
                today);
        }

        await transaction.CommitAsync();
        return ComprasMapper.ToResponseDto(compra);
    }

    public async Task AnularCompra(int id)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        var compra = await _compraRepository.GetById(id)
            ?? throw new NotFoundException("Compra", id);

        if (compra.Estado != EstadoRegistrada)
        {
            throw new ConflictException($"La compra '{id}' no se puede anular porque su estado es '{compra.Estado}'.");
        }

        if (!await _compraRepository.TrySetEstado(id, EstadoRegistrada, EstadoAnulada))
        {
            throw new ConflictException($"La compra '{id}' ya fue modificada y no se puede anular.");
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        foreach (var group in GroupDetails(compra.DetallesCompra))
        {
            if (!await _almacenProductoRepository.TrySubtractQuantity(
                    group.AlmacenId,
                    group.ProductoId,
                    group.Cantidad,
                    today))
            {
                throw new BusinessRuleException(
                    $"No se puede anular la compra '{id}': stock insuficiente para el producto '{group.ProductoId}' en el almacén '{group.AlmacenId}'.",
                    "insufficient_stock_for_annulment");
            }
        }

        await transaction.CommitAsync();
    }

    private async Task EnsureRelatedRecordsExist(CreateCompraDto dto)
    {
        if (!await _context.Proveedores.AnyAsync(proveedor => proveedor.Id == dto.ProveedorId))
        {
            throw new NotFoundException("Proveedor", dto.ProveedorId);
        }

        if (!await _context.Usuarios.AnyAsync(usuario => usuario.Id == dto.UserId))
        {
            throw new NotFoundException("Usuario", dto.UserId);
        }

        var productIds = dto.Detalles.Select(detalle => detalle.ProductoId).Distinct().ToArray();
        var existingProductIds = await _context.Productos
            .Where(producto => productIds.Contains(producto.Id))
            .Select(producto => producto.Id)
            .ToListAsync();
        var missingProductId = productIds.Except(existingProductIds).FirstOrDefault();
        if (missingProductId != 0)
        {
            throw new NotFoundException("Producto", missingProductId);
        }

        var warehouseIds = dto.Detalles.Select(detalle => detalle.AlmacenId).Distinct().ToArray();
        var existingWarehouseIds = await _context.Almacenes
            .Where(almacen => warehouseIds.Contains(almacen.Id))
            .Select(almacen => almacen.Id)
            .ToListAsync();
        var missingWarehouseId = warehouseIds.Except(existingWarehouseIds).FirstOrDefault();
        if (missingWarehouseId != 0)
        {
            throw new NotFoundException("Almacén", missingWarehouseId);
        }
    }

    private static IEnumerable<StockChange> GroupDetails(IEnumerable<CreateDetalleCompraDto> details) =>
        details.GroupBy(detalle => new { detalle.AlmacenId, detalle.ProductoId })
            .Select(group => new StockChange(
                group.Key.AlmacenId,
                group.Key.ProductoId,
                GetStockQuantity(group.Select(detalle => detalle.Cantidad))));

    private static IEnumerable<StockChange> GroupDetails(IEnumerable<Entities.DetalleCompra> details) =>
        details.GroupBy(detalle => new { detalle.AlmacenId, detalle.ProductoId })
            .Select(group => new StockChange(
                group.Key.AlmacenId,
                group.Key.ProductoId,
                GetStockQuantity(group.Select(detalle => detalle.Cantidad))));

    private static int GetStockQuantity(IEnumerable<int> quantities)
    {
        var total = quantities.Sum(quantity => (long)quantity);
        if (total > int.MaxValue)
        {
            throw new BusinessRuleException(
                "La cantidad total del producto supera el máximo permitido para el inventario.",
                "stock_quantity_exceeded");
        }

        return (int)total;
    }

    private sealed record StockChange(int AlmacenId, int ProductoId, int Cantidad);

    public async Task<byte[]> GenerateComprasReportPdf(int id)
    {
        var compra = await _compraRepository.GetById(id); 
        var totalCompra = 0m;
        if(compra == null)
        {
            throw new NotFoundException("compra", id);
        }
        QuestPDF.Settings.License = LicenseType.Community;
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.Letter);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x=>x.FontSize(12));
                page.Header().Row(row =>
                {
                    row.RelativeItem().Column(column =>
                    {
                        column.Item().Text($"Compra - {compra.Codigo}").SemiBold().FontSize(18).FontColor(Colors.Blue.Medium);
                        column.Item().Text($"Fecha - {compra.Fecha:dd/MM/yyyy}");
                        column.Item().Text($"Proveedor - {compra.Proveedor.RazonSocial}");
                    });
                });
                page.Content().PaddingVertical(2, Unit.Centimetre).Column(column =>
                {
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });
                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Producto");
                            header.Cell().Element(CellStyle).Text("Cantidad");
                            header.Cell().Element(CellStyle).Text("precio");
                            header.Cell().Element(CellStyle).Text("Total");
                            static IContainer CellStyle(IContainer container)
                            {
                                return container.DefaultTextStyle(x=>x.SemiBold()).Padding(3).Border(1).BorderColor(Colors.Grey.Lighten3);
                            }
                        });
                        foreach(var item in compra.DetallesCompra)
                        {
                            var totalItem = item.Cantidad * item.PrecioUnitarioCompra;
                            totalCompra += totalItem;
                            table.Cell().Element(CellStyle).Text(item.Producto.Nombre);
                            table.Cell().Element(CellStyle).Text(item.Cantidad.ToString());
                            table.Cell().Element(CellStyle).Text(item.PrecioUnitarioCompra.ToString());
                            table.Cell().Element(CellStyle).Text(totalItem.ToString());
                            static IContainer CellStyle(IContainer container)
                            {
                                return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).PaddingVertical(3);
                            }
                        }
                    });
                    column.Item().AlignRight().Text($"TOTAL: {totalCompra - (compra.DescuentoTotal ?? 0m)}").SemiBold().FontSize(14);
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Comprobante de venta");
                    x.Line("blumbitMktc.com").FontSize(10).FontColor(Colors.Grey.Lighten5);
                });
            });
        });
        return document.GeneratePdf();
    }
}
