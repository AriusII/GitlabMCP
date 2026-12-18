namespace GitlabMCP.Contracts.Packages;

public sealed record PackageListResult(IReadOnlyList<PackageSummary> Packages, bool Truncated);