using BlumbitMktC.Dto;

namespace BlumbitMktC.Services;

public interface IClientesService
{
    Task<IEnumerable<ClienteResponseDto>> GetAll();
    Task<ClienteResponseDto> GetById(int id);
    Task<ClienteResponseDto> Create(CreateClienteDto dto);
    Task<ClienteResponseDto> Update(int id, UpdateClienteDto dto);
    Task Delete(int id);
}
