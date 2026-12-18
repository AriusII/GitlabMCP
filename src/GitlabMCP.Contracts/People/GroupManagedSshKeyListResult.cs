namespace GitlabMCP.Contracts.People;

public sealed record GroupManagedSshKeyListResult(IReadOnlyList<GroupManagedSshKeySummary> Keys, bool Truncated);