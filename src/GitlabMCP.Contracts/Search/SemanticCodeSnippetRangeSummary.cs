namespace GitlabMCP.Contracts.Search;

/// <summary>One matched line range within a semantic code search hit.</summary>
public sealed record SemanticCodeSnippetRangeSummary(
    int? StartLine,
    int? EndLine,
    string? Content,
    double? Score);