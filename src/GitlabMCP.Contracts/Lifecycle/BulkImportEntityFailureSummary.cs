namespace GitlabMCP.Contracts.Lifecycle;

public sealed record BulkImportEntityFailureSummary(
    string? Relation,
    string? ExceptionMessage,
    string? ExceptionClass,
    string? SourceUrl,
    string? SourceTitle);