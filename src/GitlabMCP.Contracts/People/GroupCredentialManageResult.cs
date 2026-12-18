namespace GitlabMCP.Contracts.People;

/// <summary>
///     Covers every branch <c>gitlab_manage_group_credential</c> can take. <see cref="RotatedSecret" /> is a
///     sixth deliberate secret exception alongside <see cref="ImpersonationTokenCreated" />,
///     <see cref="RunnerRegistrationResult" />, <see cref="ResourceAccessTokenCreated" /> and
///     <see cref="PersonalAccessTokenCreated" />: rotating a group-enterprise-user's personal access token is
///     the only moment GitLab discloses its plaintext, and it is populated only for that one branch — every
///     other branch (revoke, or rotating a resource access token, which GitLab answers with no content) leaves
///     it null.
/// </summary>
public sealed record GroupCredentialManageResult(string Kind, string Action, long CredentialId, string? RotatedSecret);