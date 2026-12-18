namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Minimal projection of <c>GitLab.Client.Models.GitLabJob</c> for resource-group occupancy —
///     not the full CI/CD job surface (the cicd domain owns that one separately).
/// </summary>
public sealed record JobSummary(
    long Id,
    string? Status,
    string? Stage,
    string? Name,
    string? Ref,
    DateTimeOffset? CreatedAt,
    string? WebUrl);