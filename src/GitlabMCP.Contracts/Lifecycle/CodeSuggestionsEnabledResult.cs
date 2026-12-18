namespace GitlabMCP.Contracts.Lifecycle;

/// <summary>
///     All-scalar acknowledgement — reaching this point without an exception already means Code Suggestions is
///     enabled, so the tool returns this bare rather than through <see cref="GitLabContent" />.
/// </summary>
public sealed record CodeSuggestionsEnabledResult(bool Enabled);