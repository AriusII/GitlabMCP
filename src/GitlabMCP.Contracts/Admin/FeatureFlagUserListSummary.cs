namespace GitlabMCP.Contracts.Admin;

public sealed record FeatureFlagUserListSummary(
    long Id,
    long Iid,
    string? Name,
    string? UserXids,
    long? ProjectId,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt);