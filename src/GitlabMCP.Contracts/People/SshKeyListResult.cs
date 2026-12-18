namespace GitlabMCP.Contracts.People;

public sealed record SshKeyListResult(IReadOnlyList<SshKeySummary> Keys, bool Truncated);