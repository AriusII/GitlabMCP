namespace GitlabMCP.Contracts.People;

/// <summary>
///     GitLab's pending-members endpoint documents no fixed response schema and every field is optional on
///     purpose: an unredeemed email invite carries only <see cref="Email" />, with no <see cref="Id" />,
///     <see cref="Username" /> or <see cref="WebUrl" /> — mirroring <c>GitLabPendingMember</c>. Projecting
///     <see cref="Email" /> here is deliberate, not an oversight of the mcp-untrusted-content PII rule: for an
///     unredeemed invite it is the *only* identifier GitLab returns, and the existing invitation tools in
///     this same file already expose <c>InviteEmail</c> for the identical reason.
/// </summary>
public sealed record PendingGroupMemberSummary(
    long? Id,
    string? Name,
    string? Username,
    string? Email,
    string? WebUrl,
    bool? Approved,
    bool? Invited);