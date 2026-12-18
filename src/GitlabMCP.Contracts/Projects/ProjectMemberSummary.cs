namespace GitlabMCP.Contracts.Projects;

public sealed record ProjectMemberSummary(
    long Id,
    string? Username,
    string? Name,
    string? State,
    string? WebUrl);