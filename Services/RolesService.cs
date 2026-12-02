using System;
using BlumbitMktC.Entities;
using BlumbitMktC.Repository;

namespace BlumbitMktC.Services;

public class RolesService(RolesRepository rolesRepository)
{
    private readonly RolesRepository _rolesRepository = rolesRepository;

    public async Task<IEnumerable<Roles>> GetAllRoles()
    {
        return await _rolesRepository.GetAllRoles();
    }

    public async Task<Roles> GetRolById(int id)
    {
        return await _rolesRepository.GetRolById(id);
    }

    public async Task<Roles> CreateRol(Roles rol)
    {
        return await _rolesRepository.CreateRol(rol);
    }

    public async Task<Roles> UpdateRol(int id, Roles rol)
    {
        return await _rolesRepository.UpdateRol(rol);
    }

    public async Task DeleteRol(Roles rol)
    {
        await _rolesRepository.DeleteRol(rol);
    }
}
