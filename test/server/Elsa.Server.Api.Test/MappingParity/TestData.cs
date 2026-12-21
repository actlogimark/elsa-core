using Elsa.Models;
using Elsa.Services;
using Elsa.Services.Models;
using NodaTime;

namespace Elsa.Server.Api.Test.MappingParity
{
    /// <summary>Objects with every member filled, so that a member a mapper leaves out or handles differently shows.</summary>
    internal static class TestData
    {
        public static WorkflowDefinition WorkflowDefinition() => new()
        {
            Id = "version-1",
            DefinitionId = "definition-1",
            TenantId = "tenant-1",
            Name = "Order",
            DisplayName = "Order workflow",
            Description = "Handles an order",
            Channel = "orders",
            Version = 3,
            Variables = Variables(),
            CustomAttributes = new Variables().Set("Owner", "ACT"),
            ContextOptions = new WorkflowContextOptions { ContextType = typeof(string), ContextFidelity = WorkflowContextFidelity.Activity },
            IsSingleton = true,
            PersistenceBehavior = WorkflowPersistenceBehavior.ActivityExecuted,
            DeleteCompletedInstances = true,
            IsPublished = true,
            IsLatest = true,
            Tag = "tag-1",
            CreatedAt = Instant.FromUtc(2026, 12, 20, 8, 30),
            Activities = new List<ActivityDefinition>
            {
                new()
                {
                    ActivityId = "activity-1",
                    Type = "WriteLine",
                    Name = "write",
                    DisplayName = "Write a line",
                    Description = "Writes",
                    X = 10,
                    Y = 20,
                    PersistWorkflow = true,
                    LoadWorkflowContext = true,
                    SaveWorkflowContext = true,
                    Properties = new List<ActivityDefinitionProperty> { ActivityDefinitionProperty.Liquid("Text", "{{ Variables.Name }}") },
                    PropertyStorageProviders = new Dictionary<string, string> { ["Text"] = "Transient" }
                },
                new() { ActivityId = "activity-2", Type = "Finish" }
            },
            Connections = new List<ConnectionDefinition> { new("activity-1", "activity-2", "Done") }
        };

        public static WorkflowInstance WorkflowInstance()
        {
            var instance = new WorkflowInstance
            {
                Id = "instance-1",
                DefinitionId = "definition-1",
                DefinitionVersionId = "version-1",
                TenantId = "tenant-1",
                Version = 3,
                WorkflowStatus = WorkflowStatus.Suspended,
                CorrelationId = "correlation-1",
                ContextType = "System.String",
                ContextId = "context-1",
                Name = "Order 42",
                CreatedAt = Instant.FromUtc(2026, 12, 20, 8, 30),
                LastExecutedAt = Instant.FromUtc(2026, 12, 20, 8, 31),
                FinishedAt = Instant.FromUtc(2026, 12, 20, 8, 32),
                CancelledAt = Instant.FromUtc(2026, 12, 20, 8, 33),
                FaultedAt = Instant.FromUtc(2026, 12, 20, 8, 34),
                Variables = Variables(),
                Input = new WorkflowInputReference("Transient"),
                Output = new WorkflowOutputReference("Transient", "activity-2"),
                ActivityData = new Dictionary<string, IDictionary<string, object?>>
                {
                    ["activity-1"] = new Dictionary<string, object?> { ["Text"] = "Hello", ["Lines"] = new List<string> { "a", "b" } }
                },
                Metadata = new Dictionary<string, object?> { ["Line"] = "L1", ["Count"] = 7, ["Nothing"] = null },
                BlockingActivities = new HashSet<BlockingActivity> { new("activity-1", "WriteLine") { Tag = "tag-1" } },
                ScheduledActivities = new SimpleStack<ScheduledActivity>(new[] { new ScheduledActivity("activity-2", "input") }),
                Scopes = new SimpleStack<ActivityScope>(new[] { new ActivityScope("activity-1") { Variables = new Variables().Set("Index", 2) } }),
                CurrentActivity = new ScheduledActivity("activity-1", new Dictionary<string, object?> { ["Key"] = "Value" }),
                LastExecutedActivityId = "activity-1"
            };

            instance.Faults = new SimpleStack<WorkflowFault>(new[]
            {
                new WorkflowFault(SimpleException.FromException(new InvalidOperationException("Broken", new ArgumentException("Inner"))), "Broken", "activity-1", "input", true)
            });

            return instance;
        }

        /// <summary>A workflow with two activities and a composite activity that holds one of its own, connected in a row.</summary>
        public static WorkflowBlueprint WorkflowBlueprint()
        {
            // The constructor the workflow registry uses: it makes the workflow its own parent.
            var workflow = new WorkflowBlueprint(
                "definition-1",
                3,
                "version-1",
                "tenant-1",
                true,
                "Order",
                "Order workflow",
                "Handles an order",
                true,
                true,
                "tag-1",
                "orders",
                Variables(),
                new Variables().Set("Owner", "ACT"),
                new WorkflowContextOptions { ContextType = typeof(string), ContextFidelity = WorkflowContextFidelity.Activity },
                WorkflowPersistenceBehavior.ActivityExecuted,
                true,
                Array.Empty<IActivityBlueprint>(),
                Array.Empty<IConnection>(),
                new ActivityPropertyProviders())
            {
                IsDisabled = true,
                LoadWorkflowContext = true,
                SaveWorkflowContext = true,
                Source = "source",
                X = 1,
                Y = 2
            };

            var first = new ActivityBlueprint
            {
                Id = "activity-1",
                Parent = workflow,
                Name = "write",
                DisplayName = "Write a line",
                Description = "Writes",
                Type = "WriteLine",
                PersistWorkflow = true,
                LoadWorkflowContext = true,
                SaveWorkflowContext = true,
                Source = "source",
                X = 10,
                Y = 20
            };

            var composite = new CompositeActivityBlueprint { Id = "activity-2", Parent = workflow, Type = "Composite", Name = "composite" };
            var inner = new ActivityBlueprint { Id = "activity-3", Parent = composite, Type = "Finish" };
            composite.Activities.Add(inner);

            workflow.Activities = new List<IActivityBlueprint> { first, composite };
            workflow.Connections = new List<IConnection> { new Connection(first, composite, "Done") };

            return workflow;
        }

        private static Variables Variables() => new Variables()
            .Set("Name", "Anvil")
            .Set("Quantity", 2)
            .Set("Lines", new List<string> { "a", "b" })
            .Set("Nothing", null);
    }
}
