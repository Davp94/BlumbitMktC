using BlumbitMktC.Dto;
using BlumbitMktC.Entities;

namespace BlumbitMktC.Mappers;

public static class ClientesMapper
{
    public static ClienteResponseDto ToResponseDto(Clientes cliente) =>
        new(cliente.Id, cliente.NombreCompleto, cliente.NroIdentificacion, cliente.FechaNacimiento,
            cliente.Telefono, cliente.Correo, cliente.Estado);

    public static Clientes ToEntity(CreateClienteDto dto) =>
        new()
        {
            NombreCompleto = dto.NombreCompleto,
            NroIdentificacion = dto.NroIdentificacion,
            FechaNacimiento = dto.FechaNacimiento,
            Telefono = dto.Telefono,
            Correo = dto.Correo,
            Estado = dto.Estado
        };
}
