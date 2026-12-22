using System;

namespace BlumbitMktC.Dto.File;

public record StoredFile(string key, string fileName, string contentType, long size);

public record FileMetaData(string key, string fileName, string contentType, long size, DateTime lastModifiedUtc);

// public record FileListPage(IReadOnlyList<Fil>);