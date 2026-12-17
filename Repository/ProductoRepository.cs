using System;
using BlumbitMktC.Common.Dto;
using BlumbitMktC.Data;
using BlumbitMktC.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Repository;

public class ProductoRepository(AppDbContext context) : IProductoRepository
{
    private readonly AppDbContext _context = context;

    public async Task<(List<Productos>, int TotalCount)> GetProductosPaged(PageRequest request)
    {
        var query = _context.Productos
            .Include(p=>p.CategoriaId)
            .AsQueryable();
        
        query = ApplySearch(query, request.Search);
        query = ApplyFilters(query, request);

        var totalCount = await query.CountAsync();

        query = ApplySorting(query, request.SortBy, request.SortOrder);

        var items = await query
            .Skip((request.PageNumber -1)* request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();
        
        return (items, totalCount);
    }

    private static IQueryable<Productos> ApplySearch(IQueryable<Productos> query, string? search)
    {
        if(string.IsNullOrWhiteSpace(search))
        {
            return query;
        }

        var pattern = ToContainsPattern(search);
        return query.Where(p=>
            EF.Functions.ILike(p.Nombre, pattern) ||
            (p.Descripcion != null && EF.Functions.ILike(p.Descripcion, pattern)) ||
            (p.CodigoBarra != null && EF.Functions.ILike(p.CodigoBarra, pattern)) ||
            (p.Marca != null && EF.Functions.ILike(p.Marca, pattern)) ||
            (p.Categoria != null && EF.Functions.ILike(p.Categoria.Nombre, pattern))
            );
    }

    private static IQueryable<Productos> ApplyFilters(IQueryable<Productos> query, PageRequest request)
    {
        if(request.Estado.HasValue)
        {
            query = query.Where(p => p.Estado == request.Estado.Value);
        }
        if(!string.IsNullOrWhiteSpace(request.CategoriaNombre))
        {
            var pattern = ToContainsPattern(request.CategoriaNombre);
            query = query.Where(p=>p.Categoria != null && EF.Functions.ILike(p.Categoria.Nombre, pattern));
        }
        if(!string.IsNullOrWhiteSpace(request.Descripcion))
        {
            var pattern = ToContainsPattern(request.Descripcion);
            query = query.Where(p=>p.Descripcion != null && EF.Functions.ILike(p.Descripcion, pattern));
        }
        if(!string.IsNullOrWhiteSpace(request.Marca))
        {
            var pattern = ToContainsPattern(request.Marca);
            query = query.Where(p=>p.Marca != null && EF.Functions.ILike(p.Marca, pattern));
        }
        return query;
    }

    private static IQueryable<Productos> ApplySorting(IQueryable<Productos> query, string? sortBy, string? sortOrder)
    {
        var descending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
        var normalized = NormalizeSortBy(sortBy);

        IOrderedQueryable<Productos> ordered = normalized switch
        {
            "id" => descending ? query.OrderByDescending(p=>p.Id) : query.OrderBy(p=>p.Id),
            "descripcion" => descending ? query.OrderByDescending(p=>p.Descripcion) : query.OrderBy(p=>p.Descripcion),
            "codigobarra" => descending ? query.OrderByDescending(p=>p.CodigoBarra) : query.OrderBy(p=>p.CodigoBarra),
            "marca" => descending ? query.OrderByDescending(p=>p.Marca) : query.OrderBy(p=>p.Marca),
            "nombre" => descending ? query.OrderByDescending(p=>p.Nombre) : query.OrderBy(p=>p.Nombre),
            _ => descending ? query.OrderByDescending(p=>p.Nombre) : query.OrderBy(p=>p.Nombre),
            
        };

        return ordered.ThenBy(p=>p.Id);
    }

    private static string ToContainsPattern(string value)
    {
        var valueFormatted = value.Trim()
                        .Replace("\\", "\\\\")
                        .Replace("%", "\\%")
                        .Replace("_", "\\_"); 

        return $"%{valueFormatted}%";
    }

    private static string NormalizeSortBy(string? sortBy)
    {
        return (sortBy ?? string.Empty)
            .Trim()
            .Replace("_", string.Empty)
            .Replace("-", string.Empty)
            .ToLowerInvariant();
    }
}
