namespace GitlabMCP.Contracts.Discussion;

public sealed record SuggestionResult(
    long Id,
    int? FromLine,
    int? ToLine,
    bool? Appliable,
    bool? Applied,
    string? FromContent,
    string? ToContent);