namespace GitlabMCP.Contracts.Discussion;

public sealed record EventSummary(
    long Id,
    string? ActionName,
    string? TargetType,
    string? TargetTitle,
    string? AuthorUsername,
    DateTimeOffset? CreatedAt,
    long? ProjectId);