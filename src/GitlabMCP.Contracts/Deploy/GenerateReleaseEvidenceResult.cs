namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Result of collecting a fresh evidence snapshot: the release's full, updated evidence list.
///     Wraps via <see cref="GitLabContent" /> — <see cref="ReleaseEvidenceSummary" /> carries GitLab text.
/// </summary>
public sealed record GenerateReleaseEvidenceResult(string? TagName, IReadOnlyList<ReleaseEvidenceSummary> Evidences);