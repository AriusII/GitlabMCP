namespace GitlabMCP.Contracts.Code;

public sealed record ProtectedTagSummary(
    string? Name,
    IReadOnlyList<AccessLevelSummary> CreateAccessLevels);