namespace GitlabMCP.Contracts.Infra;

public sealed record DependencySummary(
    string? Name,
    string? Version,
    string? PackageManager,
    string? DependencyFilePath,
    bool? Malware,
    IReadOnlyList<DependencyVulnerabilitySummary> Vulnerabilities,
    IReadOnlyList<DependencyLicenseSummary> Licenses);