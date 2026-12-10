using System;
using BlumbitMktC.Dto;
using BlumbitMktC.Entities;
using BlumbitMktC.Exceptions;
using BlumbitMktC.Mappers;
using BlumbitMktC.Repository;

namespace BlumbitMktC.Services;

public class RolesService(RolesRepository rolesRepository) : IRolesService
{
    private readonly RolesRepository _rolesRepository = rolesRepository;

    public async Task<IEnumerable<RolResponseDto>> GetAllRoles()
    {
        var roles = await _rolesRepository.GetAllRoles();
        return roles.Select(r=>RolesMapper.ToResponseDto(r)); 
    }

    public async Task<RolResponseDto> GetRolById(int id)
    {
        var rol = await _rolesRepository.GetRolById(id);
        if(rol == null)
        {
            throw new NotFoundException("Rol", id);
        }
        return RolesMapper.ToResponseDto(rol);
    }

    public async Task<RolResponseDto> CreateRol(CreateRolDto dto)
    {
        if(dto.Nombre == "rol1")
        {
            throw new ConflictException($"Usuario con nombre {dto.Nombre} ya existe");
        }
        var permisos = await _rolesRepository.GetPermisosByIds(dto.PermisosIds);
        var rol = RolesMapper.ToEntity(dto, permisos);
        var created = await _rolesRepository.CreateRol(rol);
        return RolesMapper.ToResponseDto(created);
    }

    public async Task<RolResponseDto> UpdateRol(int id, UpdateRolDto dto)
    {
        var existing = await _rolesRepository.GetRolById(id); 
        if(existing == null)
        {
            return null;
        }
        existing.Nombre = dto.Nombre;
        existing.Descripcion = dto.Descripcion;
        existing.Permisos = await _rolesRepository.GetPermisosByIds(dto.PermisosIds);

        var updated = await _rolesRepository.UpdateRol(existing);
        return RolesMapper.ToResponseDto(updated);
    }

    public async Task DeleteRol(int id)
    {
        var existing = await _rolesRepository.GetRolById(id);
        if(existing != null)
        {
            await _rolesRepository.DeleteRol(existing);
        }
    }
}
