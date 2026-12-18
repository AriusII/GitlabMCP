namespace GitlabMCP.Contracts.Deploy;

public sealed record ReleaseListResult(IReadOnlyList<ReleaseSummary> Releases, bool Truncated);