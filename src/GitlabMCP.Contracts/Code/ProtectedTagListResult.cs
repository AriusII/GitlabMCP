namespace GitlabMCP.Contracts.Code;

public sealed record ProtectedTagListResult(IReadOnlyList<ProtectedTagSummary> Tags, bool Truncated);