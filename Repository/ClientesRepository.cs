using BlumbitMktC.Data;
using BlumbitMktC.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Repository;

public class ClientesRepository(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    public async Task<IEnumerable<Clientes>> GetAll() => await _context.Clientes.ToListAsync();

    public async Task<Clientes?> GetById(int id) =>
        await _context.Clientes.FirstOrDefaultAsync(item => item.Id == id);

    public async Task<Clientes> Create(Clientes cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        return cliente;
    }

    public async Task<Clientes> Update(Clientes cliente)
    {
        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();
        return cliente;
    }

    public async Task Delete(Clientes cliente)
    {
        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
    }
}
