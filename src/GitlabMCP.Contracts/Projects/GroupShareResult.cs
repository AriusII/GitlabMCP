namespace GitlabMCP.Contracts.Projects;

public sealed record GroupShareResult(GroupSummary? Group, bool Unshared);