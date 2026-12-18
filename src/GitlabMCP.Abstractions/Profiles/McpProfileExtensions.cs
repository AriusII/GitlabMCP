namespace GitlabMCP.Abstractions.Profiles;

/// <summary>Maps an operator-selected <see cref="McpProfile" /> onto the <see cref="Grant" /> bit(s) it exposes.</summary>
public static class McpProfileExtensions
{
    /// <summary>
    ///     True iff a primitive carrying <paramref name="grant" /> is visible under <paramref name="profile" />.
    ///     <see cref="McpProfile.FullPermission" /> sees anything not <see cref="Grant.None" /> — it is defined
    ///     as the union (DEC-005), so it must never be listed as its own bit here.
    /// </summary>
    public static bool IsVisibleIn(this Grant grant, McpProfile profile)
    {
        return profile switch
        {
            McpProfile.Maintainer => grant.HasFlag(Grant.Maintainer),
            McpProfile.Developer => grant.HasFlag(Grant.Developer),
            McpProfile.DevOps => grant.HasFlag(Grant.DevOps),
            McpProfile.FullPermission => grant != Grant.None,
            _ => throw new ArgumentOutOfRangeException(nameof(profile), profile, "Unhandled McpProfile.")
        };
    }
}