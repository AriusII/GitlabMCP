namespace GitlabMCP.Contracts.Lifecycle;

/// <summary>
///     Shared shape for the two library types this resolves to (<c>GitLabMlflowModelVersion</c> and
///     <c>GitLabMlModelVersion</c>) — identical properties, two separate CLR types depending on which of
///     the three underlying endpoints answered. See <c>LifecycleMapper</c>'s two <c>ToSummary</c> overloads.
/// </summary>
public sealed record MlModelVersionSummary(
    string? Name,
    string? Version,
    long? CreatedAtUnixMs,
    long? UpdatedAtUnixMs,
    string? UserId,
    string? CurrentStage,
    string? Description,
    string? Source,
    string? RunId,
    string? Status,
    string? StatusMessage,
    IReadOnlyList<MlExperimentTag> Tags,
    string? RunLink,
    IReadOnlyList<string> Aliases);