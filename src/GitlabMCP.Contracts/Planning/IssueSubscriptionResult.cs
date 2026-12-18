namespace GitlabMCP.Contracts.Planning;

public sealed record IssueSubscriptionResult(long Iid, string? Title, bool? Subscribed, string? WebUrl);