namespace GitlabMCP.Contracts.Code;

/// <summary>Protected-branch/tag, push-rule and pull-mirror projection records (domain "code").</summary>
public sealed record AccessLevelSummary(int AccessLevel, string? AccessLevelDescription);