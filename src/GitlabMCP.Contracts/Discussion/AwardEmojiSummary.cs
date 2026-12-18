namespace GitlabMCP.Contracts.Discussion;

public sealed record AwardEmojiSummary(
    long Id,
    string? Name,
    string? AuthorUsername,
    DateTimeOffset? CreatedAt,
    string? Url);