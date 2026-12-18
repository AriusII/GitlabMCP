namespace GitlabMCP.Contracts.Lifecycle;

public sealed record DictionaryTableSummary(
    string? TableName,
    IReadOnlyList<string> FeatureCategories,
    string? TableSize);