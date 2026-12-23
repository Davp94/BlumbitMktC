using BlumbitMktC.Data;
using BlumbitMktC.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Repository;

public class DetalleCompraRepository(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    public async Task<IEnumerable<DetalleCompra>> GetAll() =>
        await _context.Set<DetalleCompra>()
            .Include(detalle => detalle.Compra)
            .Include(detalle => detalle.Producto)
            .Include(detalle => detalle.Almacen)
            .ToListAsync();

    public async Task<DetalleCompra?> GetById(int id) =>
        await _context.Set<DetalleCompra>()
            .Include(detalle => detalle.Compra)
            .Include(detalle => detalle.Producto)
            .Include(detalle => detalle.Almacen)
            .FirstOrDefaultAsync(detalle => detalle.Id == id);

    public async Task<DetalleCompra> Create(DetalleCompra detalle)
    {
        _context.Set<DetalleCompra>().Add(detalle);
        await _context.SaveChangesAsync();
        return detalle;
    }

    public async Task<DetalleCompra> Update(DetalleCompra detalle)
    {
        _context.Set<DetalleCompra>().Update(detalle);
        await _context.SaveChangesAsync();
        return detalle;
    }

    public async Task Delete(DetalleCompra detalle)
    {
        _context.Set<DetalleCompra>().Remove(detalle);
        await _context.SaveChangesAsync();
    }
}
