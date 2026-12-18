namespace GitlabMCP.Contracts.Lifecycle;

public sealed record JiraForgeSubscriptionSummary(
    DateTimeOffset? CreatedAt,
    string? UnlinkPath,
    string? GroupName,
    string? GroupFullName,
    string? GroupDescription,
    string? GroupAvatarUrl);