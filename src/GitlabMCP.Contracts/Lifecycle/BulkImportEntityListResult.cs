namespace GitlabMCP.Contracts.Lifecycle;

public sealed record BulkImportEntityListResult(IReadOnlyList<BulkImportEntitySummary> Entities, bool Truncated);