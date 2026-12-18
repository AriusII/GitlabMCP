namespace GitlabMCP.Contracts.Planning;

public sealed record TodoSummary(
    long Id,
    string? ActionName,
    string? State,
    string? TargetType,
    string? TargetUrl,
    string? ProjectPath,
    DateTimeOffset? CreatedAt);