namespace GitlabMCP.Contracts.Discussion;

public sealed record DiscussionSummary(
    string Id,
    bool? IndividualNote,
    bool? Resolvable,
    bool? Resolved,
    IReadOnlyList<NoteSummary> Notes,
    bool Truncated);