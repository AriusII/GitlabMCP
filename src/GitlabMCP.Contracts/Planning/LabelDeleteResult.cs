namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Bare record: <see cref="Name" /> is the caller-supplied identifier that named the label to
///     delete, not GitLab-authored text; <see cref="Deleted" /> is a server-computed scalar
///     (<c>ILabelsClient.DeleteAsync</c>/<c>DeleteForGroupAsync</c> return no body).
/// </summary>
public sealed record LabelDeleteResult(string Name, bool Deleted);