namespace GitlabMCP.Contracts.Projects;

public sealed record StorageMoveSummary(
    long Id,
    string? State,
    DateTimeOffset? CreatedAt,
    string? SourceStorageName,
    string? DestinationStorageName,
    string? ErrorMessage,
    long? ProjectId,
    string? ProjectPathWithNamespace);