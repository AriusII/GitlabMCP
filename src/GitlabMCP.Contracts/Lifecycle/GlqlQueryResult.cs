namespace GitlabMCP.Contracts.Lifecycle;

/// <summary>
///     <see cref="NodesJson" /> carries the query's matching rows as raw JSON text: the library types this
///     field as an untyped <c>JsonElement</c> because GLQL's row shape depends on the query's own
///     <c>display:</c> clause, so there is no fixed schema for this server to project against. The tool
///     truncates it to <c>MaxDuoResponseChars</c> before wrapping.
/// </summary>
public sealed record GlqlQueryResult(
    bool? Success,
    string? Error,
    int? Count,
    string? NodesJson,
    bool? HasNextPage,
    string? EndCursor,
    IReadOnlyList<GlqlFieldSummary> Fields);