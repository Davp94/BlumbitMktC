using BlumbitMktC.Data;
using BlumbitMktC.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Repository;

public class ProveedoresRepository(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    public async Task<IEnumerable<Proveedores>> GetAll() => await _context.Proveedores.ToListAsync();

    public async Task<Proveedores?> GetById(int id) =>
        await _context.Proveedores.FirstOrDefaultAsync(item => item.Id == id);

    public async Task<Proveedores> Create(Proveedores proveedor)
    {
        _context.Proveedores.Add(proveedor);
        await _context.SaveChangesAsync();
        return proveedor;
    }

    public async Task<Proveedores> Update(Proveedores proveedor)
    {
        _context.Proveedores.Update(proveedor);
        await _context.SaveChangesAsync();
        return proveedor;
    }

    public async Task Delete(Proveedores proveedor)
    {
        _context.Proveedores.Remove(proveedor);
        await _context.SaveChangesAsync();
    }
}
