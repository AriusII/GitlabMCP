namespace GitlabMCP.Contracts.People;

public sealed record CurrentUserResult(EnterpriseUserSummary Account, UserCountsSummary? Counts);