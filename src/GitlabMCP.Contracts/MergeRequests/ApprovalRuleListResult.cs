namespace GitlabMCP.Contracts.MergeRequests;

public sealed record ApprovalRuleListResult(IReadOnlyList<ApprovalRuleSummary> Rules, bool Truncated);