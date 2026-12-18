using JobSummary = GitlabMCP.Contracts.Cicd.JobSummary;

namespace GitlabMCP.Mapping.Cicd;

/// <summary>Projects job and job-artifact-entry DTOs into the owned "cicd" records.</summary>
public static class JobMapper
{
    public static JobSummary ToSummary(GitLabJob job)
    {
        return new JobSummary(
            job.Id,
            job.Status,
            job.Stage,
            job.Name,
            job.Ref,
            job.CreatedAt,
            job.StartedAt,
            job.FinishedAt,
            job.Duration,
            job.WebUrl?.ToString(),
            job.AllowFailure,
            job.Coverage,
            job.FailureReason,
            job.User?.Username,
            job.Pipeline?.Id,
            job.Commit?.ShortId,
            null);
    }

    public static JobSummary ToSummary(GitLabBridge bridge)
    {
        return new JobSummary(
            bridge.Id,
            bridge.Status,
            bridge.Stage,
            bridge.Name,
            bridge.Ref,
            bridge.CreatedAt,
            bridge.StartedAt,
            bridge.FinishedAt,
            bridge.Duration,
            bridge.WebUrl?.ToString(),
            bridge.AllowFailure,
            bridge.Coverage,
            bridge.FailureReason,
            bridge.User?.Username,
            bridge.Pipeline?.Id,
            bridge.Commit?.ShortId,
            bridge.DownstreamPipeline?.Id);
    }

    public static JobArtifactEntrySummary ToSummary(GitLabJobArtifactEntry entry)
    {
        return new JobArtifactEntrySummary(
            entry.Name,
            entry.Path,
            entry.Type?.ToString(),
            entry.Size,
            entry.Mode);
    }
}