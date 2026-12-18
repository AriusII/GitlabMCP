namespace GitlabMCP.Contracts.Projects;

public sealed record TopicSummary(
    long Id,
    string? Name,
    string? Title,
    string? Description,
    int? TotalProjectsCount,
    string? AvatarUrl);