namespace GitlabMCP.Contracts.Infra;

public sealed record ErrorTrackingClientKeyListResult(
    IReadOnlyList<ErrorTrackingClientKeySummary> Keys,
    bool Truncated);