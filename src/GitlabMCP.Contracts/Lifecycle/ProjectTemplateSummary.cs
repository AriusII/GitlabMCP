namespace GitlabMCP.Contracts.Lifecycle;

/// <summary>
///     Import/export, ML experiment tracking and Duo Chat projection records ("lifecycle" domain).
///     GitLab Duo Chat's own answer is wrapped as raw text via <see cref="GitLabContent.WrapText" /> instead
///     of a record here (its shape is an untyped <c>JsonElement</c> envelope on the library side — see
///     <c>LifecycleTools.DuoChatAsync</c>), so no record exists for it.
/// </summary>

// --- gitlab_list_project_templates ---
public sealed record ProjectTemplateSummary(string Key, string? Name);

// --- gitlab_list_bulk_import_entities / gitlab_create_bulk_import ---

// --- gitlab_list_ml_experiments / gitlab_create_ml_experiment ---

// --- gitlab_get_group_export_download_info ---

// --- gitlab_export_project ---

// --- gitlab_get_project_export_status ---

// --- gitlab_import_project_from_git / gitlab_get_project_import_status ---

// --- gitlab_import_project_from_github ---

// --- gitlab_get_project_template ---

// --- gitlab_export_group ---

// --- gitlab_get_group_relations_export_status ---

// --- gitlab_list_bulk_imports ---

// --- gitlab_list_bulk_import_entity_failures ---

// --- gitlab_import_github_gists ---

// --- gitlab_create_ml_run / gitlab_get_ml_run / gitlab_search_ml_runs / gitlab_update_ml_run ---

// --- gitlab_log_ml_run_data ---

// --- gitlab_list_ml_models / gitlab_create_ml_model / gitlab_delete_ml_model ---

// --- gitlab_get_ml_model_version ---

// --- gitlab_duo_execute_glql_query ---

// --- gitlab_duo_check_code_suggestions_enabled ---

// --- gitlab_register_ai_agent_identity ---

// --- gitlab_list_ai_agent_sessions / gitlab_create_ai_agent_session / gitlab_complete_ai_agent_session ---

// --- gitlab_list_experiments ---

// --- gitlab_get_experiment_assignment / gitlab_force_experiment_assignment ---

// --- gitlab_list_admin_model_records ---

// --- gitlab_get_database_dictionary_table ---

// --- gitlab_ingest_rollout_event ---

// --- gitlab_list_jira_forge_subscriptions / gitlab_delete_jira_forge_subscription ---

// --- gitlab_register_mobile_push_subscription ---

// --- gitlab_unregister_mobile_push_subscription ---