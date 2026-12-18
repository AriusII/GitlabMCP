namespace GitlabMCP.Contracts.Lifecycle;

public sealed record BulkImportListResult(IReadOnlyList<BulkImportSummary> Imports, bool Truncated);