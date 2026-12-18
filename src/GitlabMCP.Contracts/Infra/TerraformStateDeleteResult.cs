namespace GitlabMCP.Contracts.Infra;

public sealed record TerraformStateDeleteResult(string StateName, bool Deleted);