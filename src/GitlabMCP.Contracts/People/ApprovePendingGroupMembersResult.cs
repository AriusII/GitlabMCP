namespace GitlabMCP.Contracts.People;

/// <summary>
///     Both the one-membership and approve-all endpoints return no body; every field here is the caller's
///     own input, so this is the rare bare-record case.
/// </summary>
public sealed record ApprovePendingGroupMembersResult(long? MembershipId, bool ApprovedAll);