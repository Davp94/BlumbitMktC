using BlumbitMktC.Data;
using BlumbitMktC.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Repository;

public class AlmacenesRepository(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    public async Task<IEnumerable<Almacenes>> GetAll() => await _context.Almacenes.ToListAsync();

    public async Task<Almacenes?> GetById(int id) =>
        await _context.Almacenes.FirstOrDefaultAsync(item => item.Id == id);

    public async Task<Almacenes> Create(Almacenes almacen)
    {
        _context.Almacenes.Add(almacen);
        await _context.SaveChangesAsync();
        return almacen;
    }

    public async Task<Almacenes> Update(Almacenes almacen)
    {
        _context.Almacenes.Update(almacen);
        await _context.SaveChangesAsync();
        return almacen;
    }

    public async Task Delete(Almacenes almacen)
    {
        _context.Almacenes.Remove(almacen);
        await _context.SaveChangesAsync();
    }
}
