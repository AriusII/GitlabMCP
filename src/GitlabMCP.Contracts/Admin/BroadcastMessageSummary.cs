namespace GitlabMCP.Contracts.Admin;

public sealed record BroadcastMessageSummary(
    long Id,
    string? Message,
    DateTimeOffset? StartsAt,
    DateTimeOffset? EndsAt,
    string? Color,
    string? Font,
    IReadOnlyList<int> TargetAccessLevels,
    string? TargetPath,
    string? BroadcastType,
    string? Theme,
    bool? Dismissable,
    bool? Active);