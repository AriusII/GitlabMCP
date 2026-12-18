namespace GitlabMCP.Contracts.Lifecycle;

public sealed record BulkImportEntityFailureListResult(
    IReadOnlyList<BulkImportEntityFailureSummary> Failures,
    bool Truncated);