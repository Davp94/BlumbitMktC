using System;
using BlumbitMktC.Dto;

namespace BlumbitMktC.Services;

public class UsuariosMockService : IUsuariosService
{
    public Task<UsuarioDto> CreateUsuario(CreateUsuarioDto dto)
    {
        throw new NotImplementedException();
    }

    public Task DeleteUsuario(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<UsuarioDto>> GetAllUsuarios()
    {
        throw new NotImplementedException();
    }

    public Task<UsuarioDto> GetUsuarioById(int id)
    {   
        throw new NotImplementedException();
    }

    public Task<UsuarioDto> UpdateUsuario(int id, UpdateUsuarioDto dto)
    {
        throw new NotImplementedException();
    }
}
