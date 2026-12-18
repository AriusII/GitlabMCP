namespace GitlabMCP.Contracts.People;

/// <summary>
///     Deleting a SAML group link returns no body; both fields are the caller's own input, so this is the
///     rare bare-record case.
/// </summary>
public sealed record SamlGroupLinkDeletionResult(string SamlGroupName, string? Provider);