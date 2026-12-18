namespace GitlabMCP.Contracts.Discussion;

public sealed record DraftNoteSummary(
    long Id,
    string? Note,
    string? DiscussionId,
    string? CommitId,
    bool? ResolveDiscussion);