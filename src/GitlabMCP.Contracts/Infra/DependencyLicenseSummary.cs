namespace GitlabMCP.Contracts.Infra;

public sealed record DependencyLicenseSummary(
    string? SpdxIdentifier,
    string? Name,
    string? Url);