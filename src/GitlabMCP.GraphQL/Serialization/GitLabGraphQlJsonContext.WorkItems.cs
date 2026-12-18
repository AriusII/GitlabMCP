using GitlabMCP.GraphQL.Models;

namespace GitlabMCP.GraphQL.Serialization;

[JsonSerializable(typeof(GraphQlError))]
[JsonSerializable(typeof(GraphQlErrorLocation))]
[JsonSerializable(typeof(PageInfo))]
[JsonSerializable(typeof(WorkItemNode))]
[JsonSerializable(typeof(WorkItemTypeNode))]
[JsonSerializable(typeof(WorkItemWidgetEntry))]
[JsonSerializable(typeof(WorkItemLabel))]
[JsonSerializable(typeof(WorkItemUser))]
[JsonSerializable(typeof(WorkItemChildConnection))]
[JsonSerializable(typeof(WorkItemState))]
// ListGroupEpics
[JsonSerializable(typeof(GraphQlRequest<ListGroupEpicsVariables>))]
[JsonSerializable(typeof(GraphQlResponse<ListGroupEpicsData>))]
[JsonSerializable(typeof(ListGroupEpicsGroup))]
[JsonSerializable(typeof(WorkItemNodeConnection))]
// GetEpicByIid
[JsonSerializable(typeof(GraphQlRequest<GetEpicByIidVariables>))]
[JsonSerializable(typeof(GraphQlResponse<GetEpicByIidData>))]
[JsonSerializable(typeof(GetEpicByIidGroup))]
// GetEpicWorkItemTypeId
[JsonSerializable(typeof(GraphQlRequest<GetEpicWorkItemTypeIdVariables>))]
[JsonSerializable(typeof(GraphQlResponse<GetEpicWorkItemTypeIdData>))]
[JsonSerializable(typeof(GetEpicWorkItemTypeIdGroup))]
[JsonSerializable(typeof(WorkItemTypeConnection))]
// CreateEpic
[JsonSerializable(typeof(GraphQlRequest<CreateEpicVariables>))]
[JsonSerializable(typeof(GraphQlResponse<CreateEpicData>))]
[JsonSerializable(typeof(WorkItemCreateInput))]
[JsonSerializable(typeof(WorkItemDescriptionWidgetInput))]
[JsonSerializable(typeof(WorkItemLabelsWidgetInput))]
[JsonSerializable(typeof(WorkItemAssigneesWidgetInput))]
[JsonSerializable(typeof(WorkItemStartAndDueDateWidgetInput))]
[JsonSerializable(typeof(WorkItemHierarchyWidgetInput))]
[JsonSerializable(typeof(WorkItemCreatePayload))]
// UpdateEpic
[JsonSerializable(typeof(GraphQlRequest<UpdateEpicVariables>))]
[JsonSerializable(typeof(GraphQlResponse<UpdateEpicData>))]
[JsonSerializable(typeof(WorkItemUpdateInput))]
[JsonSerializable(typeof(WorkItemLabelsUpdateWidgetInput))]
[JsonSerializable(typeof(WorkItemUpdatePayload))]
// DeleteEpic
[JsonSerializable(typeof(GraphQlRequest<DeleteEpicVariables>))]
[JsonSerializable(typeof(GraphQlResponse<DeleteEpicData>))]
[JsonSerializable(typeof(WorkItemDeleteInput))]
[JsonSerializable(typeof(WorkItemDeletePayload))]
[JsonSerializable(typeof(WorkItemDeleteNamespace))]
// AddNoteToEpic
[JsonSerializable(typeof(GraphQlRequest<AddNoteToEpicVariables>))]
[JsonSerializable(typeof(GraphQlResponse<AddNoteToEpicData>))]
[JsonSerializable(typeof(CreateNoteInput))]
[JsonSerializable(typeof(CreateNotePayload))]
[JsonSerializable(typeof(NoteNode))]
// GetEpicChildren
[JsonSerializable(typeof(GraphQlRequest<GetEpicChildrenVariables>))]
[JsonSerializable(typeof(GraphQlResponse<GetEpicChildrenData>))]
[JsonSerializable(typeof(WorkItemHierarchyHolder))]
public sealed partial class GitLabGraphQlJsonContext;