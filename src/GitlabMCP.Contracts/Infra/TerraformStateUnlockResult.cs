namespace GitlabMCP.Contracts.Infra;

public sealed record TerraformStateUnlockResult(string StateName, bool Forced, bool Unlocked);