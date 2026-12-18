namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     A participant in an issue's discussion — deliberately excludes every PII/secret field on
///     <c>GitLabUser</c> (Email, CommitEmail, Identities, ScimIdentities, IsAdmin, Note, CustomAttributes).
/// </summary>
public sealed record ParticipantSummary(long Id, string? Username, string? Name, string? WebUrl);