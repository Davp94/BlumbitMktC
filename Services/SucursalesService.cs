using BlumbitMktC.Dto;
using BlumbitMktC.Exceptions;
using BlumbitMktC.Mappers;
using BlumbitMktC.Repository;

namespace BlumbitMktC.Services;

public class SucursalesService(SucursalesRepository repository) : ISucursalesService
{
    public async Task<IEnumerable<SucursalResponseDto>> GetAll() =>
        (await repository.GetAll()).Select(SucursalesMapper.ToResponseDto);

    public async Task<SucursalResponseDto> GetById(int id) =>
        SucursalesMapper.ToResponseDto(await Find(id));

    public async Task<SucursalResponseDto> Create(CreateSucursalDto dto) =>
        SucursalesMapper.ToResponseDto(await repository.Create(SucursalesMapper.ToEntity(dto)));

    public async Task<SucursalResponseDto> Update(int id, UpdateSucursalDto dto)
    {
        var sucursal = await Find(id);
        sucursal.Nombre = dto.Nombre;
        sucursal.Direccion = dto.Direccion;
        sucursal.Telefono = dto.Telefono;
        sucursal.Ciudad = dto.Ciudad;
        return SucursalesMapper.ToResponseDto(await repository.Update(sucursal));
    }

    public async Task Delete(int id)
    {
        var sucursal = await Find(id);
        if (await repository.HasAlmacenes(id))
        {
            throw new ConflictException($"No se puede eliminar la sucursal '{id}' porque tiene almacenes asociados.");
        }

        await repository.Delete(sucursal);
    }

    private async Task<Entities.Sucursales> Find(int id) =>
        await repository.GetById(id) ?? throw new NotFoundException("Sucursal", id);
}
