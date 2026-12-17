using BlumbitMktC.Dto;

namespace BlumbitMktC.Services;

public interface ICategoriasService
{
    Task<IEnumerable<CategoriaResponseDto>> GetAllCategorias();

    Task<CategoriaResponseDto> GetCategoriaById(int id);

    Task<CategoriaResponseDto> CreateCategoria(CreateCategoriaDto dto);

    Task<CategoriaResponseDto> UpdateCategoria(int id, UpdateCategoriaDto dto);

    Task DeleteCategoria(int id);
}
