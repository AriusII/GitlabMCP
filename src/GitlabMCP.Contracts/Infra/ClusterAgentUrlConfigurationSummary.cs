namespace GitlabMCP.Contracts.Infra;

/// <summary>
///     The public half of a receptive agent's connection material (address, public cert, TLS host) —
///     never <c>ClientKey</c> (the private key): <c>GitLabClusterAgentUrlConfiguration</c>, the read model
///     GitLab returns, has no such property, so the private key supplied at creation is never readable back.
/// </summary>
public sealed record ClusterAgentUrlConfigurationSummary(
    long Id,
    long? AgentId,
    string? Url,
    string? PublicKey,
    string? ClientCert,
    string? CaCert,
    string? TlsHost);