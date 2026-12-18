namespace GitlabMCP.Contracts.Admin;

/// <summary>
///     A registered OAuth application, instance-wide or per-user depending on which tool returned it.
///     <c>GitLabApplication</c> (the type this is projected from) deliberately carries no secret member --
///     GitLab discloses the client secret only from the create/renew operations, projected separately as
///     <see cref="OAuthApplicationWithSecretSummary" />.
/// </summary>
public sealed record OAuthApplicationSummary(
    long Id,
    string? ApplicationId,
    string? ApplicationName,
    string? CallbackUrl,
    bool? Confidential,
    IReadOnlyList<string> Scopes);