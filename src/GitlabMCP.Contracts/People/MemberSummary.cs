namespace GitlabMCP.Contracts.People;

public sealed record MemberSummary(
    long Id,
    string? Username,
    string? Name,
    string? State,
    int AccessLevel,
    bool? Locked,
    bool? IsUsingSeat,
    DateTimeOffset? CreatedAt,
    DateOnly? ExpiresAt,
    string? WebUrl);