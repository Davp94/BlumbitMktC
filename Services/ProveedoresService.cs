using BlumbitMktC.Dto;
using BlumbitMktC.Exceptions;
using BlumbitMktC.Mappers;
using BlumbitMktC.Repository;

namespace BlumbitMktC.Services;

public class ProveedoresService(ProveedoresRepository repository) : IProveedoresService
{
    public async Task<IEnumerable<ProveedorResponseDto>> GetAll() =>
        (await repository.GetAll()).Select(ProveedoresMapper.ToResponseDto);

    public async Task<ProveedorResponseDto> GetById(int id) =>
        ProveedoresMapper.ToResponseDto(await Find(id));

    public async Task<ProveedorResponseDto> Create(CreateProveedorDto dto) =>
        ProveedoresMapper.ToResponseDto(await repository.Create(ProveedoresMapper.ToEntity(dto)));

    public async Task<ProveedorResponseDto> Update(int id, UpdateProveedorDto dto)
    {
        var proveedor = await Find(id);
        proveedor.RazonSocial = dto.RazonSocial;
        proveedor.NroIdentificacion = dto.NroIdentificacion;
        proveedor.Contacto = dto.Contacto;
        proveedor.Telefono = dto.Telefono;
        proveedor.Correo = dto.Correo;
        proveedor.Observaciones = dto.Observaciones;
        proveedor.Estado = dto.Estado;
        return ProveedoresMapper.ToResponseDto(await repository.Update(proveedor));
    }

    public async Task Delete(int id) => await repository.Delete(await Find(id));

    private async Task<Entities.Proveedores> Find(int id) =>
        await repository.GetById(id) ?? throw new NotFoundException("Proveedor", id);
}
