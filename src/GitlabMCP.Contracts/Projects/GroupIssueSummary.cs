namespace GitlabMCP.Contracts.Projects;

public sealed record GroupIssueSummary(
    long Iid,
    long? ProjectId,
    string? Title,
    string? State,
    string? Author,
    IReadOnlyList<string> Labels,
    string? WebUrl,
    DateTimeOffset? UpdatedAt);