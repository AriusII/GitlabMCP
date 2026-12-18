namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record GetEpicWorkItemTypeIdGroup(bool? EpicsEnabled, WorkItemTypeConnection WorkItemTypes);