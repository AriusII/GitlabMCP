namespace GitlabMCP.Contracts.Code;

public sealed record TagSummary(
    string? Name,
    string? Message,
    string? Target,
    string? CommitId,
    bool? Protected);