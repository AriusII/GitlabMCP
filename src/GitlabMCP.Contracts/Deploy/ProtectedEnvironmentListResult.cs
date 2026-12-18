namespace GitlabMCP.Contracts.Deploy;

public sealed record ProtectedEnvironmentListResult(
    IReadOnlyList<ProtectedEnvironmentSummary> Environments,
    bool Truncated);