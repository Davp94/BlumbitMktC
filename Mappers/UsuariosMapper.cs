using System;
using BlumbitMktC.Dto;
using BlumbitMktC.Entities;

namespace BlumbitMktC.Mappers;

public static class UsuariosMapper
{
    public static UsuarioDto ToResponseDto(Usuarios usuarios)
    {
        var rolIds = usuarios.UsuarioRoles
        .Where(ur=>ur.IsActive)
        .Select(ur=>ur.RolId)
        .ToArray();
        return new UsuarioDto(usuarios.Id, usuarios.Name, usuarios.Email, rolIds);
    }

    public static Usuarios ToEntity(CreateUsuarioDto dto)
    {
        var usuarios = new Usuarios
        {
            Name = dto.Email,
            Email = dto.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        foreach(var rolId in dto.RolIds)
        {
            usuarios.UsuarioRoles.Add(new UsuarioRoles
            {
                RolId = rolId,
                CreateAt = DateTime.UtcNow,
                IsActive = true
            });
        }

        return usuarios;

    }

    public static void ApplyUpdate(Usuarios usuario, UpdateUsuarioDto dto)
    {
        usuario.Name = dto.Name;
        usuario.Email = dto.Email;
        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            usuario.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);    
        }
        
        var targetRolIds = dto.RolIds.ToHashSet();

        foreach(var existing in usuario.UsuarioRoles)
        {
            existing.IsActive = targetRolIds.Contains(existing.RolId);
        }

        var existingRolIds = usuario.UsuarioRoles.Select(ur=>ur.RolId).ToHashSet(); 
        foreach (var rolId in targetRolIds)
        {
            if(!existingRolIds.Contains(rolId))
            {
                usuario.UsuarioRoles.Add(new UsuarioRoles
                {
                    UsuarioId = usuario.Id,
                    RolId = rolId,
                    CreateAt = DateTime.UtcNow,
                    IsActive = true
                });
            }
        }
    }

}
