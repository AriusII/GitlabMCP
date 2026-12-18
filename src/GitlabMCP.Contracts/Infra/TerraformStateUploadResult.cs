namespace GitlabMCP.Contracts.Infra;

/// <summary><c>StateName</c> here is the caller's own input, echoed back — never GitLab-authored text.</summary>
public sealed record TerraformStateUploadResult(string StateName, bool Uploaded);