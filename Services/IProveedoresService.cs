using BlumbitMktC.Dto;

namespace BlumbitMktC.Services;

public interface IProveedoresService
{
    Task<IEnumerable<ProveedorResponseDto>> GetAll();
    Task<ProveedorResponseDto> GetById(int id);
    Task<ProveedorResponseDto> Create(CreateProveedorDto dto);
    Task<ProveedorResponseDto> Update(int id, UpdateProveedorDto dto);
    Task Delete(int id);
}
