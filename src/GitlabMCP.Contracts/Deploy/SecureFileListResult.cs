namespace GitlabMCP.Contracts.Deploy;

public sealed record SecureFileListResult(IReadOnlyList<SecureFileSummary> SecureFiles, bool Truncated);