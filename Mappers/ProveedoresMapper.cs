using BlumbitMktC.Dto;
using BlumbitMktC.Entities;

namespace BlumbitMktC.Mappers;

public static class ProveedoresMapper
{
    public static ProveedorResponseDto ToResponseDto(Proveedores proveedor) =>
        new(proveedor.Id, proveedor.RazonSocial, proveedor.NroIdentificacion, proveedor.Contacto,
            proveedor.Telefono, proveedor.Correo, proveedor.Observaciones, proveedor.Estado);

    public static Proveedores ToEntity(CreateProveedorDto dto) =>
        new()
        {
            RazonSocial = dto.RazonSocial,
            NroIdentificacion = dto.NroIdentificacion,
            Contacto = dto.Contacto,
            Telefono = dto.Telefono,
            Correo = dto.Correo,
            Observaciones = dto.Observaciones,
            Estado = dto.Estado
        };
}
