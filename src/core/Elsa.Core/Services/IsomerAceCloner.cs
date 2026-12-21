using System.Collections.Generic;
using Elsa.Models;
using IsomerAce;

namespace Elsa.Services
{
    /// <summary>
    /// Clones an object with IsomerAce: a new object whose public members are set from the original's.
    /// It is a copy one level deep. For a workflow definition and a workflow instance, each collection member
    /// is a collection of its own that holds the elements of the original's, and a null one becomes empty;
    /// the elements and the other objects are shared with the original. Setting the faults of an instance moves
    /// its obsolete single fault into them, as the instance itself does.
    /// </summary>
    public class IsomerAceCloner : ICloner
    {
        static IsomerAceCloner()
        {
            Mapper<WorkflowDefinition, WorkflowDefinition>.Configure(map => map
                .CopyCollections()
                .EmptyCollectionsForNull());

            // A SimpleStack is a class of Elsa's own, so the stacks are copied here.
            Mapper<WorkflowInstance, WorkflowInstance>.Configure(map => map
                .CopyCollections()
                .EmptyCollectionsForNull()
                .Set(instance => instance.Metadata, instance => new Dictionary<string, object?>(instance.Metadata))
                .Set(instance => instance.ActivityData, instance => instance.ActivityData == null
                    ? new Dictionary<string, IDictionary<string, object?>>()
                    : new Dictionary<string, IDictionary<string, object?>>(instance.ActivityData))
                .Set(instance => instance.Faults, instance => Copy(instance.Faults))
                .Set(instance => instance.ScheduledActivities, instance => Copy(instance.ScheduledActivities))
                .Set(instance => instance.Scopes, instance => Copy(instance.Scopes)));
        }

        /// <summary>
        /// Makes sure the pairs above are configured. For code that maps a workflow definition or a workflow instance
        /// onto another without going through a cloner, such as a store.
        /// </summary>
        public static void EnsureConfigured()
        {
        }

        private static SimpleStack<T> Copy<T>(SimpleStack<T>? stack) => stack == null ? new SimpleStack<T>() : new SimpleStack<T>(stack);

        public T Clone<T>(T source) => Mapper<T>.Map(source);
    }
}
