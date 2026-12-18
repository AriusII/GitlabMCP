namespace GitlabMCP.Contracts.People;

/// <summary>
///     Approving returns the new <see cref="GitLabMember" /> (projected via <see cref="Member" />); denying
///     returns no body at all. One record covers both so the tool declares a single return shape — GitLab
///     text can appear in <see cref="Member" />, so the whole record is wrapped either way.
/// </summary>
public sealed record AccessRequestReviewResult(long UserId, string Decision, MemberSummary? Member);