namespace GitlabMCP.Contracts.Admin;

public sealed record BroadcastMessageListResult(IReadOnlyList<BroadcastMessageSummary> Messages, bool Truncated);