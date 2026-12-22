using BlumbitMktC.Dto;
using BlumbitMktC.Exceptions;
using BlumbitMktC.Mappers;
using BlumbitMktC.Repository;

namespace BlumbitMktC.Services;

public class AlmacenesService(AlmacenesRepository repository, SucursalesRepository sucursalesRepository)
    : IAlmacenesService
{
    public async Task<IEnumerable<AlmacenResponseDto>> GetAll() =>
        (await repository.GetAll()).Select(AlmacenesMapper.ToResponseDto);

    public async Task<AlmacenResponseDto> GetById(int id) =>
        AlmacenesMapper.ToResponseDto(await Find(id));

    public async Task<AlmacenResponseDto> Create(CreateAlmacenDto dto)
    {
        await EnsureSucursalExists(dto.SucursalId);
        return AlmacenesMapper.ToResponseDto(await repository.Create(AlmacenesMapper.ToEntity(dto)));
    }

    public async Task<AlmacenResponseDto> Update(int id, UpdateAlmacenDto dto)
    {
        await EnsureSucursalExists(dto.SucursalId);
        var almacen = await Find(id);
        almacen.Nombre = dto.Nombre;
        almacen.Codigo = dto.Codigo;
        almacen.Descripcion = dto.Descripcion;
        almacen.SucursalId = dto.SucursalId;
        return AlmacenesMapper.ToResponseDto(await repository.Update(almacen));
    }

    public async Task Delete(int id) => await repository.Delete(await Find(id));

    private async Task<Entities.Almacenes> Find(int id) =>
        await repository.GetById(id) ?? throw new NotFoundException("Almacén", id);

    private async Task EnsureSucursalExists(int id)
    {
        if (await sucursalesRepository.GetById(id) is null)
        {
            throw new NotFoundException("Sucursal", id);
        }
    }
}
