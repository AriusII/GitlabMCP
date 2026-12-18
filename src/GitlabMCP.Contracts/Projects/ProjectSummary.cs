namespace GitlabMCP.Contracts.Projects;

/// <summary>
///     Projects/groups/namespaces projection records. Every record here that carries a GitLab-authored
///     string (a name, path, description, filename, error message, ...) is returned only via
///     <c>GitLabContent.Wrap</c> — never raw. The handful that hold nothing but caller-supplied ids and
///     server-computed booleans (the delete-result records) are the deliberate bare-record exception.
/// </summary>
public sealed record ProjectSummary(
    long Id,
    string? Name,
    string? PathWithNamespace,
    string? Description,
    string? Visibility,
    string? WebUrl,
    string? DefaultBranch,
    DateTimeOffset? CreatedAt,
    bool? Archived,
    int? StarCount,
    int? ForksCount);

// ---------------------------------------------------------------------------------------------
// Chunk 2 additions: group lifecycle/sharing, group special-user/audit reads, group security
// settings, project uploads (upload/download), and namespaces. Every record below that carries a
// GitLab-authored string is returned only via GitLabContent.Wrap; the handful that hold nothing
// but caller-supplied echoes and server-computed booleans/counts are bare-record exceptions,
// named per DEC-007/mcp-untrusted-content Step 1's flat string test.

// ---------------------------------------------------------------------------------------------
// Chunk 3 additions: project aliases (get/delete), topics (get/upsert/merge), badges
// (get/update/delete), custom attributes (get/delete), avatar download, storage-move creation,
// and organizations (create/delete). Every record below that carries a GitLab-authored string is
// returned only via GitLabContent.Wrap; the bare-record exceptions are named per DEC-007/
// mcp-untrusted-content Step 1's flat string test.