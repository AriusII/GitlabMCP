namespace GitlabMCP.Contracts.People;

public sealed record AccessRequestListResult(IReadOnlyList<AccessRequestSummary> Requests, bool Truncated);