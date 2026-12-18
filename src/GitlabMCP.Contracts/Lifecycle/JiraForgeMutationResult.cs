namespace GitlabMCP.Contracts.Lifecycle;

/// <summary>
///     The underlying <c>GitLabJiraConnectResult.Success</c> is typed as an untyped <c>JsonElement</c> rather
///     than a bool, so this preserves it as raw JSON text rather than guessing a fixed shape.
/// </summary>
public sealed record JiraForgeMutationResult(string? SuccessJson);