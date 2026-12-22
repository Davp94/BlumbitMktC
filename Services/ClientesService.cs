using BlumbitMktC.Dto;
using BlumbitMktC.Exceptions;
using BlumbitMktC.Mappers;
using BlumbitMktC.Repository;

namespace BlumbitMktC.Services;

public class ClientesService(ClientesRepository repository) : IClientesService
{
    public async Task<IEnumerable<ClienteResponseDto>> GetAll() =>
        (await repository.GetAll()).Select(ClientesMapper.ToResponseDto);

    public async Task<ClienteResponseDto> GetById(int id) =>
        ClientesMapper.ToResponseDto(await Find(id));

    public async Task<ClienteResponseDto> Create(CreateClienteDto dto) =>
        ClientesMapper.ToResponseDto(await repository.Create(ClientesMapper.ToEntity(dto)));

    public async Task<ClienteResponseDto> Update(int id, UpdateClienteDto dto)
    {
        var cliente = await Find(id);
        cliente.NombreCompleto = dto.NombreCompleto;
        cliente.NroIdentificacion = dto.NroIdentificacion;
        cliente.FechaNacimiento = dto.FechaNacimiento;
        cliente.Telefono = dto.Telefono;
        cliente.Correo = dto.Correo;
        cliente.Estado = dto.Estado;
        return ClientesMapper.ToResponseDto(await repository.Update(cliente));
    }

    public async Task Delete(int id) => await repository.Delete(await Find(id));

    private async Task<Entities.Clientes> Find(int id) =>
        await repository.GetById(id) ?? throw new NotFoundException("Cliente", id);
}
