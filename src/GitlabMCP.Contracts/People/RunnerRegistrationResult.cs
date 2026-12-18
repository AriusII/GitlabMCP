namespace GitlabMCP.Contracts.People;

/// <summary>
///     The third deliberate secret exception: registering a runner has no purpose unless the one-time
///     registration token reaches the caller.
/// </summary>
public sealed record RunnerRegistrationResult(long Id, string Token, DateTimeOffset? TokenExpiresAt);