namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Confirms a review-app deletion request was submitted. Every field is a non-string scalar, so the
///     tool returning this declares the bare record rather than <see cref="GitLabContent.Wrap{T}" />. GitLab
///     computes a scheduled/preview list for this call but <c>IEnvironmentsClient.DeleteReviewAppsAsync</c>
///     deliberately discards it rather than surfacing it as a typed result - see that method's own remarks
///     - so there is nothing else to report here.
/// </summary>
public sealed record ReviewAppDeletionResult(bool DryRun, DateTimeOffset? Before, int? Limit, bool Requested);