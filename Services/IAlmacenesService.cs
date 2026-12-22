using BlumbitMktC.Dto;

namespace BlumbitMktC.Services;

public interface IAlmacenesService
{
    Task<IEnumerable<AlmacenResponseDto>> GetAll();
    Task<AlmacenResponseDto> GetById(int id);
    Task<AlmacenResponseDto> Create(CreateAlmacenDto dto);
    Task<AlmacenResponseDto> Update(int id, UpdateAlmacenDto dto);
    Task Delete(int id);
}
