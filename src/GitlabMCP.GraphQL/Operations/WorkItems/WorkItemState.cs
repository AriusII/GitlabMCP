namespace GitlabMCP.GraphQL.Operations.WorkItems;

/// <summary>GitLab's wire values are "OPEN"/"CLOSED" — a naming policy, not the bare generic converter, is required.</summary>
[JsonConverter(typeof(WorkItemStateJsonConverter))]
public enum WorkItemState
{
    Open,
    Closed
}