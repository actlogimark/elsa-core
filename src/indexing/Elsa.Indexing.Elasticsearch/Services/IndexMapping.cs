using System;
using Elsa.Indexing.Models;
using Elsa.Models;
using IsomerAce;
using NodaTime;

namespace Elsa.Indexing.Services
{
    /// <summary>
    /// How workflow definitions and instances map to what Elasticsearch stores, and what is found there to the index models,
    /// with IsomerAce. Members are matched by name; the times are converted here, an instant in Elsa and a UTC date and time in the index.
    /// </summary>
    public static class IndexMapping
    {
        static IndexMapping()
        {
            Mapper<WorkflowInstance, ElasticWorkflowInstance>.Configure(map => map
                .Set(index => index.CreatedAt, instance => ToDateTime(instance.CreatedAt))
                .Set(index => index.LastExecutedAt, instance => ToDateTime(instance.LastExecutedAt))
                .Set(index => index.FinishedAt, instance => ToDateTime(instance.FinishedAt))
                .Set(index => index.CancelledAt, instance => ToDateTime(instance.CancelledAt))
                .Set(index => index.FaultedAt, instance => ToDateTime(instance.FaultedAt)));

            // The old profile had this pair, a workflow definition to the index of instances, and none for a workflow
            // definition to the index of definitions, so indexing a definition failed. That pair is now mapped by name.
            Mapper<WorkflowDefinition, ElasticWorkflowInstance>.Configure(map => map
                .Set(index => index.CreatedAt, definition => ToDateTime(definition.CreatedAt)));

            Mapper<ElasticWorkflowInstance, WorkflowInstanceIndexModel>.Configure(map => map
                .Set(model => model.CreatedAt, index => ToInstant(index.CreatedAt))
                .Set(model => model.LastExecutedAt, index => ToInstant(index.LastExecutedAt))
                .Set(model => model.FinishedAt, index => ToInstant(index.FinishedAt))
                .Set(model => model.CancelledAt, index => ToInstant(index.CancelledAt))
                .Set(model => model.FaultedAt, index => ToInstant(index.FaultedAt))
                .Set(model => model.LastSavedAt, index => ToInstant(index.LastSavedAt)));

            Mapper<ElasticWorkflowDefinition, WorkflowDefinitionIndexModel>.Configure(map => map
                .EmptyCollectionsForNull());
        }

        /// <summary>Makes sure the mappings above are in place. The indexers and searchers call it before they map.</summary>
        public static void EnsureConfigured()
        {
        }

        private static DateTime ToDateTime(Instant instant) => instant.ToDateTimeUtc();
        private static DateTime? ToDateTime(Instant? instant) => instant?.ToDateTimeUtc();
        private static Instant? ToInstant(DateTime? dateTime) => dateTime != null ? ToInstant(dateTime.Value) : default(Instant?);

        // A date and time of no kind is taken as UTC.
        private static Instant ToInstant(DateTime dateTime)
        {
            var utcDateTime = dateTime.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(dateTime, DateTimeKind.Utc)
                : dateTime.ToUniversalTime();

            return Instant.FromDateTimeUtc(utcDateTime);
        }
    }
}
