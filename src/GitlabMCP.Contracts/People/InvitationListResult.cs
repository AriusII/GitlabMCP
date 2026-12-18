namespace GitlabMCP.Contracts.People;

public sealed record InvitationListResult(IReadOnlyList<InvitationResult> Invitations, bool Truncated);