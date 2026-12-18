namespace GitlabMCP.Contracts.Code;

/// <summary>
///     Push-mirror projection records (domain "code"), from <c>IRemoteMirrorsClient</c>. A push mirror is a
///     distinct resource from the project's single pull mirror (<see cref="PullMirrorSummary" /> in
///     <c>ProtectionRecords.cs</c>) — a project may configure several push mirrors, each targeting a
///     different remote that GitLab pushes every update to.
/// </summary>
public sealed record RemoteMirrorHostKeySummary(string? FingerprintSha256);