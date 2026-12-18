namespace GitlabMCP.Contracts.Infra;

public sealed record TerraformStateLockResult(string StateName, string LockId, bool Locked);