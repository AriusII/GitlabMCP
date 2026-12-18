namespace GitlabMCP.Contracts.Deploy;

public sealed record ReleaseLinkListResult(IReadOnlyList<ReleaseLinkSummary> Links, bool Truncated);