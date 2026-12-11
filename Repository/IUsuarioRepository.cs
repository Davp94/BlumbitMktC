using System;
using BlumbitMktC.Entities;

namespace BlumbitMktC.Repository;

public interface IUsuarioRepository
{
    Task<IEnumerable<Usuarios>> GetAllUsuarios();
    Task<Usuarios> GetUsuarioById(int id);
    Task<Usuarios> GetUsuarioByIdWithPermisos(int id);
    Task<Usuarios> GetUsuarioByEmailWithPermisos(string email);
    Task<bool> ExistByEmail(string email);
    Task<Usuarios> CreateUsuario(Usuarios usuario);
    Task<Usuarios> UpdateUsuario(Usuarios usuario);
    Task DeleteUsuario(Usuarios usuario);
}
