namespace GitlabMCP.Contracts.Planning;

public sealed record MilestoneSummary(
    long Id,
    long Iid,
    string? Title,
    string? Description,
    string? State,
    DateOnly? StartDate,
    DateOnly? DueDate,
    string? WebUrl);