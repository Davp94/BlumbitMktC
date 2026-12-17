using BlumbitMktC.Dto;
using BlumbitMktC.Entities;

namespace BlumbitMktC.Mappers;

public static class CategoriasMapper
{
    public static CategoriaResponseDto ToResponseDto(Categorias categoria)
    {
        return new CategoriaResponseDto(categoria.Id, categoria.Nombre, categoria.Descripcion);
    }

    public static Categorias ToEntity(CreateCategoriaDto dto)
    {
        return new Categorias
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion
        };
    }
}
