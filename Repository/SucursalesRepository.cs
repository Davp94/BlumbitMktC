using BlumbitMktC.Data;
using BlumbitMktC.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Repository;

public class SucursalesRepository(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    public async Task<IEnumerable<Sucursales>> GetAll() => await _context.Sucursales.ToListAsync();

    public async Task<Sucursales?> GetById(int id) =>
        await _context.Sucursales.FirstOrDefaultAsync(item => item.Id == id);

    public async Task<bool> HasAlmacenes(int id) =>
        await _context.Almacenes.AnyAsync(item => item.SucursalId == id);

    public async Task<Sucursales> Create(Sucursales sucursal)
    {
        _context.Sucursales.Add(sucursal);
        await _context.SaveChangesAsync();
        return sucursal;
    }

    public async Task<Sucursales> Update(Sucursales sucursal)
    {
        _context.Sucursales.Update(sucursal);
        await _context.SaveChangesAsync();
        return sucursal;
    }

    public async Task Delete(Sucursales sucursal)
    {
        _context.Sucursales.Remove(sucursal);
        await _context.SaveChangesAsync();
    }
}
