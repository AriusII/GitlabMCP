namespace GitlabMCP.Contracts.People;

public sealed record AccessRequestSummary(
    long Id,
    string? Username,
    string? Name,
    string? State,
    string? WebUrl,
    DateTimeOffset? RequestedAt);