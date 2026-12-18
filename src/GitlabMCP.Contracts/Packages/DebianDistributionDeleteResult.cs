namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     Confirmation of a delete. <see cref="Codename" /> is the caller's own input echoed back, not
///     GitLab-authored text, so the tool returns this bare (unwrapped) — same reasoning as
///     <c>LabelDeleteResult</c>/<c>WikiPageDeleteResult</c> elsewhere in this codebase.
/// </summary>
public sealed record DebianDistributionDeleteResult(string Codename, bool Deleted);