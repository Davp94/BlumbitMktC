using BlumbitMktC.Data;
using BlumbitMktC.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Repository;

public class AlmacenProductoRepository(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    public async Task<IEnumerable<AlmacenProducto>> GetAll() =>
        await _context.Set<AlmacenProducto>()
            .Include(item => item.Almacen)
            .Include(item => item.Producto)
            .ToListAsync();

    public async Task<AlmacenProducto?> GetById(int id) =>
        await _context.Set<AlmacenProducto>()
            .Include(item => item.Almacen)
            .Include(item => item.Producto)
            .FirstOrDefaultAsync(item => item.Id == id);

    public async Task<AlmacenProducto> Create(AlmacenProducto almacenProducto)
    {
        _context.Set<AlmacenProducto>().Add(almacenProducto);
        await _context.SaveChangesAsync();
        return almacenProducto;
    }

    public async Task AddQuantity(int almacenId, int productoId, int cantidad, DateOnly fechaActualizacion)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO almacen_producto (cantidad_actual, fecha_actualizacion, almacen_id, producto_id)
            VALUES ({cantidad}, {fechaActualizacion}, {almacenId}, {productoId})
            ON CONFLICT (almacen_id, producto_id)
            DO UPDATE SET
                cantidad_actual = almacen_producto.cantidad_actual + EXCLUDED.cantidad_actual,
                fecha_actualizacion = EXCLUDED.fecha_actualizacion
            """);
    }

    public async Task<bool> TrySubtractQuantity(
        int almacenId,
        int productoId,
        int cantidad,
        DateOnly fechaActualizacion) =>
        await _context.Set<AlmacenProducto>()
            .Where(item =>
                item.AlmacenId == almacenId &&
                item.ProductoId == productoId &&
                item.CantidadActual >= cantidad)
            .ExecuteUpdateAsync(updates => updates
                .SetProperty(item => item.CantidadActual, item => item.CantidadActual - cantidad)
                .SetProperty(item => item.FechaActualizacion, fechaActualizacion)) > 0;

    public async Task<AlmacenProducto> Update(AlmacenProducto almacenProducto)
    {
        _context.Set<AlmacenProducto>().Update(almacenProducto);
        await _context.SaveChangesAsync();
        return almacenProducto;
    }

    public async Task Delete(AlmacenProducto almacenProducto)
    {
        _context.Set<AlmacenProducto>().Remove(almacenProducto);
        await _context.SaveChangesAsync();
    }
}
