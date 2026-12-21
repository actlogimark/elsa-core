using System.Collections.Generic;
using System.Linq;
using Elsa.Models;
using Elsa.Server.Api.Endpoints.WorkflowDefinitions;
using Elsa.Server.Api.Endpoints.WorkflowInstances;
using Elsa.Server.Api.Endpoints.WorkflowRegistry;
using Elsa.Services.Models;
using IsomerAce;

namespace Elsa.Server.Api.Mapping
{
    /// <summary>
    /// Maps workflow blueprints, definitions and instances to the models the API returns.
    /// Members are matched by name by IsomerAce; what a name does not give is set here.
    /// </summary>
    public static class ModelMapping
    {
        static ModelMapping()
        {
            Mapper<IWorkflowBlueprint, WorkflowBlueprintModel>.Configure(map => map
                .Set(model => model.Activities, (IWorkflowBlueprint blueprint, ActivityProperties properties) => ToModels(blueprint.Activities, properties))
                .Set(model => model.Connections, blueprint => ToModels(blueprint.Connections)));

            // The summary gets a dictionary of its own, with the values of the instance's and the default comparer.
            Mapper<WorkflowInstance, WorkflowInstanceSummaryModel>.Configure(map => map
                .CopyCollections()
                .EmptyCollectionsForNull()
                .Set(model => model.Metadata, instance => new Dictionary<string, object?>(instance.Metadata)));
        }

        /// <summary>The model of a workflow blueprint, with the input and output properties of each of its activities.</summary>
        public static WorkflowBlueprintModel ToModel(IWorkflowBlueprint workflowBlueprint, ActivityProperties activityProperties) =>
            Mapper<WorkflowBlueprintModel>.With(activityProperties).Map(workflowBlueprint);

        // No sequence gives an empty list, as it did before.
        public static List<WorkflowBlueprintSummaryModel> ToSummaries(IEnumerable<IWorkflowBlueprint>? workflowBlueprints) =>
            workflowBlueprints == null ? new List<WorkflowBlueprintSummaryModel>() : Mapper<WorkflowBlueprintSummaryModel>.MapAll(workflowBlueprints);

        public static List<WorkflowInstanceSummaryModel> ToSummaries(IEnumerable<WorkflowInstance>? workflowInstances) =>
            workflowInstances == null ? new List<WorkflowInstanceSummaryModel>() : Mapper<WorkflowInstanceSummaryModel>.MapAll(workflowInstances);

        public static List<WorkflowDefinitionSummaryModel> ToSummaries(IEnumerable<WorkflowDefinition>? workflowDefinitions) =>
            workflowDefinitions == null ? new List<WorkflowDefinitionSummaryModel>() : Mapper<WorkflowDefinitionSummaryModel>.MapAll(workflowDefinitions);

        public static List<WorkflowDefinitionVersionModel> ToVersions(IEnumerable<WorkflowDefinition>? workflowDefinitions) =>
            workflowDefinitions == null ? new List<WorkflowDefinitionVersionModel>() : Mapper<WorkflowDefinitionVersionModel>.MapAll(workflowDefinitions);

        private static ICollection<ActivityBlueprintModel> ToModels(ICollection<IActivityBlueprint>? activityBlueprints, ActivityProperties properties) =>
            activityBlueprints == null ? new List<ActivityBlueprintModel>() : activityBlueprints.Select(x => ToModel(x, properties)).ToList();

        private static ICollection<ConnectionModel> ToModels(ICollection<IConnection>? connections) =>
            connections == null ? new List<ConnectionModel>() : connections.Select(ToModel).ToList();

        // An activity inside a workflow is always the plain model, also when it is a composite activity.
        private static ActivityBlueprintModel ToModel(IActivityBlueprint activityBlueprint, ActivityProperties properties) => new()
        {
            Id = activityBlueprint.Id,
            Name = activityBlueprint.Name,
            DisplayName = activityBlueprint.DisplayName,
            Description = activityBlueprint.Description,
            Type = activityBlueprint.Type,
            ParentId = activityBlueprint.Parent?.Id,
            PersistWorkflow = activityBlueprint.PersistWorkflow,
            LoadWorkflowContext = activityBlueprint.LoadWorkflowContext,
            SaveWorkflowContext = activityBlueprint.SaveWorkflowContext,
            InputProperties = properties.Input(activityBlueprint.Id),
            OutputProperties = properties.Output(activityBlueprint.Id),
            X = activityBlueprint.X,
            Y = activityBlueprint.Y
        };

        private static ConnectionModel ToModel(IConnection connection) => new()
        {
            SourceActivityId = connection.Source.Activity.Id,
            TargetActivityId = connection.Target.Activity.Id,
            Outcome = connection.Source.Outcome
        };
    }
}
