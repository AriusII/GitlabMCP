namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Metadata-only summary of a file resolved relative to the latest release (e.g. one of its
///     assets) — never the file's content. <see cref="FileName" />/<see cref="ContentType" /> are
///     server-reported, so every tool returning a record containing this wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record LatestReleaseAssetSummary(
    string? FileName,
    string? ContentType,
    long? ContentLength,
    int StatusCode);