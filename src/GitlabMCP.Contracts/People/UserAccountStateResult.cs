namespace GitlabMCP.Contracts.People;

/// <summary>
///     Every one of the nine lifecycle endpoints this covers (activate/deactivate/block/unblock/ban/unban/
///     approve/reject/disable_two_factor) returns no body; both fields are the caller's own input, so this
///     is the rare bare-record case.
/// </summary>
public sealed record UserAccountStateResult(long UserId, string Action);