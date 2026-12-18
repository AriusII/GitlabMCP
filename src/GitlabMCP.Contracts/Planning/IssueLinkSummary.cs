namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     One entry from <c>IIssuesClient.ListLinksAsync</c> — GitLab answers with the linked issue itself,
///     carrying its link id/type rather than a separate link entity (see the XML doc on that method).
/// </summary>
public sealed record IssueLinkSummary(
    long Iid,
    string? Title,
    string? State,
    long? IssueLinkId,
    string? LinkType,
    string? WebUrl);