using System;
using BlumbitMktC.Data;
using BlumbitMktC.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Repository;

public class RolesRepository(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    public async Task<IEnumerable<Roles>> GetAllRoles()
    {
        return await _context.Roles
        .Include(r=>r.Permisos).ToListAsync(); //select * from roles
    }

    public async Task<Roles> GetRolById(int id)
    {
        return await _context.Roles
            .Include(r=>r.Permisos)
            .FirstOrDefaultAsync(r=> r.Id == id); //select * from roles where id = $id
    }

    public async Task<List<Permisos>> GetPermisosByIds(List<int> permisosIds)
    {
        return await _context.Permisos
        .Where(p=> permisosIds.Contains(p.Id))
        .ToListAsync();
    }

    public async Task<Roles> CreateRol(Roles rol)
    {
        _context.Roles.Add(rol);
        await _context.SaveChangesAsync();
        return rol;
    }

    public async Task<Roles> UpdateRol(Roles rol)
    {
        _context.Roles.Update(rol);
        await _context.SaveChangesAsync();
        return rol;
    }

    public async Task DeleteRol(Roles rol)
    {
        _context.Roles.Remove(rol);
        await _context.SaveChangesAsync();
    }
}
