namespace GitlabMCP.Contracts.Search;

public sealed record TemplateCatalogListResult(IReadOnlyList<TemplateCatalogEntry> Templates, bool Truncated);