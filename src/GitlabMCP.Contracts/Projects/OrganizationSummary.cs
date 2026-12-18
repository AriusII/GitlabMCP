namespace GitlabMCP.Contracts.Projects;

public sealed record OrganizationSummary(
    long Id,
    string? Name,
    string? Path,
    string? Description,
    string? Visibility,
    string? WebUrl,
    string? AvatarUrl,
    DateTimeOffset? CreatedAt);