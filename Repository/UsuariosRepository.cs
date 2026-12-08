using System;
using BlumbitMktC.Data;
using BlumbitMktC.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Repository;

public class UsuariosRepository(AppDbContext context) : IUsuarioRepository
{
    private readonly AppDbContext _context = context;

    public async Task<IEnumerable<Usuarios>> GetAllUsuarios()
    {
        return await _context.Usuarios
            .Include(u=>u.UsuarioRoles)
            .ToListAsync();
    }

    public async Task<Usuarios> GetUsuarioById(int id)
    {
        return await _context.Usuarios
               .Include(u=>u.UsuarioRoles).FirstOrDefaultAsync(u=>u.Id == id);
    }

    public async Task<Usuarios> CreateUsuario(Usuarios usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task<Usuarios> UpdateUsuario(Usuarios usuario)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task DeleteUsuario(Usuarios usuario)
    {
        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();
    }
}
