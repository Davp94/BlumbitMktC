using System;

namespace BlumbitMktC.Common.Dto;

public record PageRequest
{
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public string? SortBy { get; set; }
    public string? SortOrder { get; set; } = "asc";

    //busqueda global
    public string? Search { get; set; }

    //filtros especificos
    public bool? Estado { get; set; }
    public string? CategoriaNombre { get; set; }
    public string? Marca { get; set; }
    public string? Descripcion { get; set; }

}
