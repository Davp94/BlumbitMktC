using BlumbitMktC.Dto;

namespace BlumbitMktC.Services;

public interface ISucursalesService
{
    Task<IEnumerable<SucursalResponseDto>> GetAll();
    Task<SucursalResponseDto> GetById(int id);
    Task<SucursalResponseDto> Create(CreateSucursalDto dto);
    Task<SucursalResponseDto> Update(int id, UpdateSucursalDto dto);
    Task Delete(int id);
}
