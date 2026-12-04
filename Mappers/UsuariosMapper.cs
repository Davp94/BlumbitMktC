using System;
using BlumbitMktC.Dto;
using BlumbitMktC.Entities;

namespace BlumbitMktC.Mappers;

public static class UsuariosMapper
{
    public static UsuarioDto ToResponseDto(Usuarios usuarios)
    {
        return new UsuarioDto(usuarios.Id, usuarios.Name, usuarios.Email);
    }

    public static Usuarios ToEntity(CreateUsuarioDto dto)
    {
        return new Usuarios
        {
            Name = dto.Email,
            Email = dto.Email,
            Password = dto.Password
        };
    }

    public static void ApplyUpdate(Usuarios usuario, UpdateUsuarioDto dto)
    {
        usuario.Name = dto.Name;
        usuario.Email = dto.Email;
        usuario.Password = dto.Password;
    }

}
