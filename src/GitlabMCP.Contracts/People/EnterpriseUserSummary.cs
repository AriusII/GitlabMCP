namespace GitlabMCP.Contracts.People;

/// <summary>
///     Users, members, tokens and access projection records (People domain). Every record here was read
///     field-by-field against the mcp-untrusted-content Step 3 secret/PII inventory before being written:
///     <c>GitLabUser.Email</c>/<c>.CommitEmail</c>/<c>.Identities</c>/<c>.ScimIdentities</c>/<c>.IsAdmin</c>/
///     <c>.Note</c>/<c>.CustomAttributes</c> and anything named <c>*Token</c> are never projected, except the
///     two tools whose entire purpose is minting a credential and returning its plaintext exactly once
///     (<see cref="ImpersonationTokenCreated" />, <see cref="RunnerRegistrationResult" />,
///     <see cref="ResourceAccessTokenCreated" />) — each documented at its declaration.
/// </summary>
public sealed record EnterpriseUserSummary(
    long Id,
    string? Username,
    string? Name,
    string? State,
    bool? Locked,
    string? WebUrl,
    DateTimeOffset? CreatedAt);

// ---- backlog-split/people/part-2.json below ----

// ---- backlog-split/people/part-3.json below ----

// ---- backlog-split/people/part-4.json below ----