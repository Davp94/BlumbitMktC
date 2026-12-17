using BlumbitMktC.Dto;
using BlumbitMktC.Exceptions;
using BlumbitMktC.Mappers;
using BlumbitMktC.Repository;

namespace BlumbitMktC.Services;

public class CategoriasService(CategoriasRepository categoriasRepository) : ICategoriasService
{
    private readonly CategoriasRepository _categoriasRepository = categoriasRepository;

    public async Task<IEnumerable<CategoriaResponseDto>> GetAllCategorias()
    {
        var categorias = await _categoriasRepository.GetAllCategorias();
        return categorias.Select(CategoriasMapper.ToResponseDto);
    }

    public async Task<CategoriaResponseDto> GetCategoriaById(int id)
    {
        var categoria = await _categoriasRepository.GetCategoriaById(id);
        if (categoria is null)
        {
            throw new NotFoundException("Categoria", id);
        }

        return CategoriasMapper.ToResponseDto(categoria);
    }

    public async Task<CategoriaResponseDto> CreateCategoria(CreateCategoriaDto dto)
    {
        var categoria = CategoriasMapper.ToEntity(dto);
        var created = await _categoriasRepository.CreateCategoria(categoria);
        return CategoriasMapper.ToResponseDto(created);
    }

    public async Task<CategoriaResponseDto> UpdateCategoria(int id, UpdateCategoriaDto dto)
    {
        var categoria = await _categoriasRepository.GetCategoriaById(id);
        if (categoria is null)
        {
            throw new NotFoundException("Categoria", id);
        }

        categoria.Nombre = dto.Nombre;
        categoria.Descripcion = dto.Descripcion;

        var updated = await _categoriasRepository.UpdateCategoria(categoria);
        return CategoriasMapper.ToResponseDto(updated);
    }

    public async Task DeleteCategoria(int id)
    {
        var categoria = await _categoriasRepository.GetCategoriaById(id);
        if (categoria is null)
        {
            throw new NotFoundException("Categoria", id);
        }

        await _categoriasRepository.DeleteCategoria(categoria);
    }
}
