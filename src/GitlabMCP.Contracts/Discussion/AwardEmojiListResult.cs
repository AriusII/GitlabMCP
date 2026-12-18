namespace GitlabMCP.Contracts.Discussion;

public sealed record AwardEmojiListResult(IReadOnlyList<AwardEmojiSummary> Reactions, bool Truncated);