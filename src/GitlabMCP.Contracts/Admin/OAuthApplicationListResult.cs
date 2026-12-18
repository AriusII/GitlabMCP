namespace GitlabMCP.Contracts.Admin;

public sealed record OAuthApplicationListResult(IReadOnlyList<OAuthApplicationSummary> Applications, bool Truncated);