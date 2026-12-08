using System;
using BlumbitMktC.Dto;

namespace BlumbitMktC.Services;

public interface IRolesService
{
    Task<IEnumerable<RolResponseDto>> GetAllRoles();

    Task<RolResponseDto> GetRolById(int id);

    Task<RolResponseDto> CreateRol(CreateRolDto dto);

    Task<RolResponseDto> UpdateRol(int id, UpdateRolDto dto);

    Task DeleteRol(int id);
}
