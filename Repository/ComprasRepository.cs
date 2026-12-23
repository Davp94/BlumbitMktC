using BlumbitMktC.Data;
using BlumbitMktC.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Repository;

public class ComprasRepository(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    public async Task<IEnumerable<Compras>> GetAll() =>
        await _context.Set<Compras>()
            .Include(compra => compra.Proveedor)
            .Include(compra => compra.Usuario)
            .Include(compra => compra.DetallesCompra)
                .ThenInclude(detalle => detalle.Producto)
            .Include(compra => compra.DetallesCompra)
                .ThenInclude(detalle => detalle.Almacen)
            .ToListAsync();

    public async Task<Compras?> GetById(int id) =>
        await _context.Set<Compras>()
            .Include(compra => compra.Proveedor)
            .Include(compra => compra.Usuario)
            .Include(compra => compra.DetallesCompra)
                .ThenInclude(detalle => detalle.Producto)
            .Include(compra => compra.DetallesCompra)
                .ThenInclude(detalle => detalle.Almacen)
            .FirstOrDefaultAsync(compra => compra.Id == id);

    public async Task<Compras?> GetByCodigo(string codigo) =>
        await _context.Set<Compras>()
            .FirstOrDefaultAsync(compra => compra.Codigo == codigo);

    public async Task<int> GetNextId() =>
        await _context.Database
            .SqlQueryRaw<int>("SELECT nextval(pg_get_serial_sequence('compras', 'id'))::integer AS \"Value\"")
            .SingleAsync();

    public async Task<bool> TrySetEstado(int id, string estadoActual, string nuevoEstado) =>
        await _context.Set<Compras>()
            .Where(compra => compra.Id == id && compra.Estado == estadoActual)
            .ExecuteUpdateAsync(updates => updates.SetProperty(compra => compra.Estado, nuevoEstado)) > 0;

    public async Task<Compras> Create(Compras compra)
    {
        _context.Set<Compras>().Add(compra);
        await _context.SaveChangesAsync();
        return compra;
    }

    public async Task<Compras> Update(Compras compra)
    {
        _context.Set<Compras>().Update(compra);
        await _context.SaveChangesAsync();
        return compra;
    }

    public async Task Delete(Compras compra)
    {
        _context.Set<Compras>().Remove(compra);
        await _context.SaveChangesAsync();
    }
}
