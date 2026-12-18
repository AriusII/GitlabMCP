namespace GitlabMCP.Contracts.Projects;

/// <summary>
///     Shared shape for a billable-seat holder, a provisioned account, or a SAML-identity user,
///     regardless of which of the two GitLab.Client models (<c>GitLabBillableMember</c> or
///     <c>GitLabUser</c>) produced it. Never projects an email address (PII on both source types) or
///     any of the fields <c>GitLabUser</c> forbids (mcp-untrusted-content Step 3).
/// </summary>
public sealed record GroupSpecialUserSummary(
    long Id,
    string? Username,
    string? Name,
    string? State,
    string? WebUrl,
    string? MembershipType,
    bool? TwoFactorEnabled);