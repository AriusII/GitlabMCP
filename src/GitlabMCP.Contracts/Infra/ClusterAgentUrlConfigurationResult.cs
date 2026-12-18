namespace GitlabMCP.Contracts.Infra;

/// <summary>Wraps a nullable configuration in a named field, since an agent has zero-or-one of these — never a list.</summary>
public sealed record ClusterAgentUrlConfigurationResult(ClusterAgentUrlConfigurationSummary? Configuration);