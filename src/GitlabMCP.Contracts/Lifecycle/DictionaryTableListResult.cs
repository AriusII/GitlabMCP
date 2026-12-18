namespace GitlabMCP.Contracts.Lifecycle;

public sealed record DictionaryTableListResult(IReadOnlyList<DictionaryTableSummary> Tables, bool Truncated);