namespace GitlabMCP.Contracts.Planning;

public sealed record ResourceEventListResult(IReadOnlyList<ResourceEventSummary> Events, bool Truncated);