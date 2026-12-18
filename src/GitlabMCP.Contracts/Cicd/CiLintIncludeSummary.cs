namespace GitlabMCP.Contracts.Cicd;

/// <summary>One <c>include:</c> entry resolved while linting a CI configuration.</summary>
public sealed record CiLintIncludeSummary(
    string? Type,
    string? Location,
    string? Blob,
    string? Raw,
    string? ContextProject,
    string? ContextSha);