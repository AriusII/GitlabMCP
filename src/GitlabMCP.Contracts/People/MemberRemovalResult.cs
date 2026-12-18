namespace GitlabMCP.Contracts.People;

/// <summary>
///     Removing a member returns no body; <see cref="Scope" /> is one of the two literals the tool itself
///     chose ("project" or "group"), not GitLab-authored text, so this is the rare bare-record case.
/// </summary>
public sealed record MemberRemovalResult(long UserId, string Scope);