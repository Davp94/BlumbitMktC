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

    public async Task<Usuarios> GetUsuarioByIdWithPermisos(int id)
    {
        return await _context.Usuarios
            .Include(u=>u.UsuarioRoles.Where(ur=>ur.IsActive))
                .ThenInclude(ur=>ur.Rol)
                .ThenInclude(r=>r.Permisos)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<Usuarios> GetUsuarioByEmailWithPermisos(string email)
    {
        return await _context.Usuarios
            .Include(u=>u.UsuarioRoles.Where(ur=>ur.IsActive))
                .ThenInclude(ur=>ur.Rol)
                .ThenInclude(r=>r.Permisos)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> ExistByEmail(string email)
    {
        return await _context.Usuarios.AnyAsync(u=>u.Email == email);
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
