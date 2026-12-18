namespace GitlabMCP.Contracts.Projects;

public sealed record ProjectInsightsResult(
    long? FetchesTotal,
    IReadOnlyDictionary<string, double>? Languages,
    string? StorageDiskPath,
    string? StorageRepositoryStorage);