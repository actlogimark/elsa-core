using System.Collections.Generic;
using System.Globalization;
using Elsa.Models;
using Elsa.Persistence.YesSql.Documents;
using IsomerAce;
using Newtonsoft.Json.Linq;

namespace Elsa.Persistence.YesSql.Mapping
{
    /// <summary>
    /// How Elsa's entities map to the documents YesSql stores and back, with IsomerAce.
    /// Members are matched by name. The id of an entity is a member of its own in the document,
    /// because the id of a document is the number YesSql gives it.
    /// </summary>
    public static class DocumentMapping
    {
        static DocumentMapping()
        {
            Mapper<WorkflowInstance, WorkflowInstanceDocument>.Configure(map => map
                .CopyCollections()
                .EmptyCollectionsForNull()
                .Ignore(document => document.Id)
                .Set(document => document.InstanceId, instance => instance.Id)
                .Set(document => document.ActivityData, instance => Copy(instance.ActivityData))
                .Set(document => document.ScheduledActivities, instance => Copy(instance.ScheduledActivities))
                .Set(document => document.Scopes, instance => Copy(instance.Scopes)));

            Mapper<WorkflowInstanceDocument, WorkflowInstance>.Configure(map => map
                .CopyCollections()
                .EmptyCollectionsForNull()
                .Set(instance => instance.Id, document => document.InstanceId)
                .Set(instance => instance.ActivityData, document => Copy(document.ActivityData))
                .Set(instance => instance.ScheduledActivities, document => Copy(document.ScheduledActivities))
                .Set(instance => instance.Scopes, document => Copy(document.Scopes)));

            Mapper<WorkflowDefinition, WorkflowDefinitionDocument>.Configure(map => map
                .CopyCollections()
                .EmptyCollectionsForNull()
                .Ignore(document => document.Id)
                .Set(document => document.DefinitionVersionId, definition => definition.Id));

            Mapper<WorkflowDefinitionDocument, WorkflowDefinition>.Configure(map => map
                .CopyCollections()
                .EmptyCollectionsForNull()
                .Set(definition => definition.Id, document => document.DefinitionVersionId));

            Mapper<WorkflowExecutionLogRecord, WorkflowExecutionLogRecordDocument>.Configure(map => map
                .Ignore(document => document.Id)
                .Set(document => document.RecordId, record => record.Id)
                .Set(document => document.Data, record => Copy(record.Data)));

            // A log record read back has the number of its document as its id, not the id it was saved with.
            // That is what the mapping gave before IsomerAce (the record's constructor took the document's id), and it is kept.
            Mapper<WorkflowExecutionLogRecordDocument, WorkflowExecutionLogRecord>.Configure(map => map
                .Set(record => record.Id, document => document.Id.ToString(CultureInfo.InvariantCulture))
                .Set(record => record.Data, document => Copy(document.Data)));

            Mapper<Bookmark, BookmarkDocument>.Configure(map => map
                .Ignore(document => document.Id)
                .Set(document => document.BookmarkId, bookmark => bookmark.Id));

            Mapper<BookmarkDocument, Bookmark>.Configure(map => map
                .Set(bookmark => bookmark.Id, document => document.BookmarkId));

            Mapper<Trigger, TriggerDocument>.Configure(map => map
                .Ignore(document => document.Id)
                .Set(document => document.TriggerId, trigger => trigger.Id));

            Mapper<TriggerDocument, Trigger>.Configure(map => map
                .Set(trigger => trigger.Id, document => document.TriggerId));
        }

        /// <summary>Makes sure the mappings above are in place. The stores call it before they map.</summary>
        public static void EnsureConfigured()
        {
        }

        private static IDictionary<string, IDictionary<string, object?>> Copy(IDictionary<string, IDictionary<string, object?>>? activityData) =>
            activityData == null ? new Dictionary<string, IDictionary<string, object?>>() : new Dictionary<string, IDictionary<string, object?>>(activityData);

        // The data of a log record is a copy of its own, and empty where there is none.
        private static JObject Copy(JObject? data) => data == null ? new JObject() : (JObject)data.DeepClone();

        // A SimpleStack is a class of Elsa's own, so the stacks are copied here.
        private static SimpleStack<T> Copy<T>(SimpleStack<T>? stack) => stack == null ? new SimpleStack<T>() : new SimpleStack<T>(stack);
    }
}
