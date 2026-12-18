namespace GitlabMCP.Contracts.People;

public sealed record SamlGroupLinkSummary(string? Name, int AccessLevel, long? MemberRoleId, string? Provider);