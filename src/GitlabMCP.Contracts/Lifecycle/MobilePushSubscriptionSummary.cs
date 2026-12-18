namespace GitlabMCP.Contracts.Lifecycle;

/// <summary>
///     All-scalar — Id and CreatedAt are the library's entire response shape for a registration, no GitLab-authored
///     string, so the tool returns this bare rather than through <see cref="GitLabContent" />.
/// </summary>
public sealed record MobilePushSubscriptionSummary(long Id, DateTimeOffset? CreatedAt);