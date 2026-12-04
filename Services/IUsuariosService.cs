using System;
using BlumbitMktC.Dto;

namespace BlumbitMktC.Services;

public interface IUsuariosService
{
    Task<IEnumerable<UsuarioDto>> GetAllUsuarios();

    Task<UsuarioDto> GetUsuarioById(int id);

    Task<UsuarioDto> CreateUsuario(CreateUsuarioDto dto);

    Task<UsuarioDto> UpdateUsuario(int id, UpdateUsuarioDto dto);

    Task DeleteUsuario(int id);
}
