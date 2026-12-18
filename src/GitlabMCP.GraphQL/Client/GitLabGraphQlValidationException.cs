using GitlabMCP.GraphQL.Models;

namespace GitlabMCP.GraphQL.Client;

/// <summary>
///     One or more GraphQL-envelope errors (HTTP 200, non-empty <c>errors</c>). Unlike
///     <c>GitLabValidationException.Errors</c> on the REST side, GraphQL has no separate "safe field name"
///     key — <see cref="GraphQlError.Message" /> is always free text (DEC-021) and must never be concatenated
///     into a plain error string; only <see cref="GraphQlError.PathString" /> is safe to relay unconditionally.
/// </summary>
public sealed class GitLabGraphQlValidationException(IReadOnlyList<GraphQlError> errors, string message)
    : GitLabGraphQlException(message)
{
    public IReadOnlyList<GraphQlError> Errors { get; } = errors;
}