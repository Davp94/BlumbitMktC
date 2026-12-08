using System;
using BlumbitMktC.Dto;
using BlumbitMktC.Entities;

namespace BlumbitMktC.Mappers;

public static class RolesMapper
{
    public static RolResponseDto ToResponseDto(Roles rol)
    {
        var permisosIds = rol.Permisos.Select(p=>p.Id).ToList();
        return new RolResponseDto(rol.Id, rol.Nombre, rol.Descripcion, permisosIds);
    }

    public static Roles ToEntity(CreateRolDto dto, List<Permisos> permisos)
    {
        return new Roles
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Permisos = permisos
        };
    }
}
