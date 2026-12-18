namespace GitlabMCP.Contracts.People;

public sealed record SamlGroupLinkListResult(IReadOnlyList<SamlGroupLinkSummary> Links, bool Truncated);