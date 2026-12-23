using System.ComponentModel.DataAnnotations.Schema;

namespace BlumbitMktC.Entities;

public class Productos
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public string? CodigoBarra { get; set; }

    public string? UnidadMedida { get; set; }

    public string? Marca { get; set; }

    public Categorias Categoria { get; set; }

    public int CategoriaId { get; set; }

    public decimal PrecioVentaActual { get; set; }

    public int? StockMinimo { get; set; }

    public string? Imagen { get; set; }

    public bool Estado { get; set; }

    public DateOnly FechaRegistro { get; set; }

    [InverseProperty(nameof(AlmacenProducto.Producto))]
    public ICollection<AlmacenProducto> AlmacenProductos { get; set; } = [];

    [InverseProperty(nameof(DetalleCompra.Producto))]
    public ICollection<DetalleCompra> DetallesCompra { get; set; } = [];
}
