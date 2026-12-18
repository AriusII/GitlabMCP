namespace GitlabMCP.Contracts.People;

public sealed record UserManageResult(
    long Id,
    string? Username,
    string? Name,
    string? State,
    string? WebUrl,
    DateTimeOffset? CreatedAt);