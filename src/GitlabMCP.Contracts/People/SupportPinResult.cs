namespace GitlabMCP.Contracts.People;

/// <summary>
///     A fourth deliberate secret exception alongside <see cref="ImpersonationTokenCreated" />,
///     <see cref="RunnerRegistrationResult" /> and <see cref="ResourceAccessTokenCreated" />: the whole purpose
///     of <c>gitlab_manage_current_user_support_pin</c> is handing this PIN to its own owner. GitLab's own
///     doc says to treat it as a secret even though it authenticates nothing by itself (GitLab Support asks
///     for it only to verify identity over a support channel).
/// </summary>
public sealed record SupportPinResult(string? Pin, DateTimeOffset? ExpiresAt);