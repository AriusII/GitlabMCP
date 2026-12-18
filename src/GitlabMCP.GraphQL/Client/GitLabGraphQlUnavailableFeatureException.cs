namespace GitlabMCP.GraphQL.Client;

/// <summary>
///     A field that should be non-null on success came back null with no matching <c>errors</c> entry —
///     GitLab's documented behaviour for a Premium/Ultimate-gated field (epics) accessed on a Free instance:
///     it does not 403, it resolves to null. DEC-020/021 requires this be surfaced as a tier problem, never a
///     null payload the model has to guess about.
/// </summary>
public sealed class GitLabGraphQlUnavailableFeatureException(string featureName, string message)
    : GitLabGraphQlException(message)
{
    public string FeatureName { get; } = featureName;
}