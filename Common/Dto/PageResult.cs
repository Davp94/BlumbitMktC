using System;

namespace BlumbitMktC.Common.Dto;

public record PageResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = [];

    public int TotalCount { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalPages => PageSize > 0 ? (int) Math.Ceiling(TotalCount/(double)PageSize): 0;
}
