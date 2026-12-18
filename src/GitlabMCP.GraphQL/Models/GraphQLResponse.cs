namespace GitlabMCP.GraphQL.Models;

/// <summary>
///     The wire shape every GraphQL-over-HTTP response body has, win or lose. HTTP 200 is not success —
///     <see cref="Errors" /> can be populated alongside a partial or null <see cref="Data" /> (DEC-021).
/// </summary>
public sealed record GraphQlResponse<TData>(TData? Data, IReadOnlyList<GraphQlError>? Errors);