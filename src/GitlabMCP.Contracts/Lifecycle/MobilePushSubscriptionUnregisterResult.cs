namespace GitlabMCP.Contracts.Lifecycle;

/// <summary>
///     All-scalar acknowledgement — the endpoint answers with no body, so the tool returns this bare rather than
///     through <see cref="GitLabContent" />.
/// </summary>
public sealed record MobilePushSubscriptionUnregisterResult(bool Unregistered);