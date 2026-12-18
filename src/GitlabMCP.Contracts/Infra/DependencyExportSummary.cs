namespace GitlabMCP.Contracts.Infra;

public sealed record DependencyExportSummary(
    long Id,
    bool? HasFinished,
    string? SelfUrl,
    string? DownloadUrl);