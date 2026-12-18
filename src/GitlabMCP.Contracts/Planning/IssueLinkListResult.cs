namespace GitlabMCP.Contracts.Planning;

public sealed record IssueLinkListResult(IReadOnlyList<IssueLinkSummary> Links, bool Truncated);