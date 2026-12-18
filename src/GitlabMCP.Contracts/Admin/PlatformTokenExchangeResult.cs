namespace GitlabMCP.Contracts.Admin;

/// <summary>
///     The JWT issued by <c>gitlab_exchange_platform_token</c>. <see cref="Token" /> is a bearer credential
///     for the target modular service -- projected anyway under the same plaintext-credential carve-out
///     PeopleTools.cs documents for personal/impersonation/resource access token creation: this tool's
///     entire purpose is minting and returning it once. Never logged or echoed by any other tool.
/// </summary>
public sealed record PlatformTokenExchangeResult(string Token);