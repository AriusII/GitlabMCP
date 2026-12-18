namespace GitlabMCP.Contracts.Packages;

public sealed record PackageFileListResult(IReadOnlyList<PackageFileSummary> Files, bool Truncated);