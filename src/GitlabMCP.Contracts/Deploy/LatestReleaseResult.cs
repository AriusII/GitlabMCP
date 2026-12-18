namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Exactly one of <see cref="Release" /> or <see cref="Asset" /> is set, depending on whether the
///     caller asked to resolve the release itself or a path relative to it.
/// </summary>
public sealed record LatestReleaseResult(LatestReleaseSummary? Release, LatestReleaseAssetSummary? Asset);