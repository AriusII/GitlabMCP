namespace GitlabMCP.Contracts.Discussion;

public sealed record EventListResult(IReadOnlyList<EventSummary> Events, bool Truncated);