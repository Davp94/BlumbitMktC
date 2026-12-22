using BlumbitMktC.Dto;
using BlumbitMktC.Entities;

namespace BlumbitMktC.Mappers;

public static class SucursalesMapper
{
    public static SucursalResponseDto ToResponseDto(Sucursales sucursal) =>
        new(sucursal.Id, sucursal.Nombre, sucursal.Direccion, sucursal.Telefono, sucursal.Ciudad);

    public static Sucursales ToEntity(CreateSucursalDto dto) =>
        new()
        {
            Nombre = dto.Nombre,
            Direccion = dto.Direccion,
            Telefono = dto.Telefono,
            Ciudad = dto.Ciudad
        };
}
