namespace GitlabMCP.Contracts.Search;

public sealed record ActiveContextConnectionListResult(
    IReadOnlyList<ActiveContextConnectionSummary> Connections,
    bool Truncated);