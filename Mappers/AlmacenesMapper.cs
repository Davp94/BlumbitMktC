using BlumbitMktC.Dto;
using BlumbitMktC.Entities;

namespace BlumbitMktC.Mappers;

public static class AlmacenesMapper
{
    public static AlmacenResponseDto ToResponseDto(Almacenes almacen) =>
        new(almacen.Id, almacen.Nombre, almacen.Codigo, almacen.Descripcion, almacen.SucursalId);

    public static Almacenes ToEntity(CreateAlmacenDto dto) =>
        new()
        {
            Nombre = dto.Nombre,
            Codigo = dto.Codigo,
            Descripcion = dto.Descripcion,
            SucursalId = dto.SucursalId
        };
}
