namespace GitlabMCP.Contracts.Infra;

public sealed record TerraformStateVersionDeleteResult(string StateName, long Serial, bool Deleted);