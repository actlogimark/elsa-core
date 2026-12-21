using Elsa.Models;
using Elsa.Services;
using IsomerAce;

namespace Elsa.Persistence.EntityFramework.Core.Stores
{
    /// <summary>
    /// Sets the values of an entity on the entity the context already holds, for a save of an entity that exists.
    /// </summary>
    public static class EntityCopy
    {
        static EntityCopy() => IsomerAceCloner.EnsureConfigured();

        /// <summary>
        /// A workflow definition and a workflow instance have their values set on the existing entity, which is returned;
        /// each collection of the existing entity becomes one of its own with the elements of the entity's.
        /// Any other entity is returned as it is and the existing one is left alone, as it was before IsomerAce.
        /// </summary>
        public static T Onto<T>(T entity, T existing) where T : class
        {
            if (entity == null)
                return existing;

            // A class derived from one of the two has the members of the workflow definition or instance set, not its own.
            if (entity is WorkflowDefinition definition && existing is WorkflowDefinition existingDefinition)
            {
                Mapper<WorkflowDefinition>.Map(definition, existingDefinition);
                return existing;
            }

            if (entity is WorkflowInstance instance && existing is WorkflowInstance existingInstance)
            {
                Mapper<WorkflowInstance>.Map(instance, existingInstance);
                return existing;
            }

            return entity;
        }
    }
}
