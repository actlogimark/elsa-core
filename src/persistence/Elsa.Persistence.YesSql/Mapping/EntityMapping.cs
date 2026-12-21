using System.Collections.Generic;
using IsomerAce;

namespace Elsa.Persistence.YesSql.Mapping
{
    /// <summary>
    /// Maps an entity to its document and back, for the stores. Nothing gives nothing: no entity gives no document,
    /// no document gives no entity, and no sequence gives an empty list.
    /// </summary>
    public static class EntityMapping<T, TDocument> where T : class where TDocument : class
    {
        static EntityMapping() => DocumentMapping.EnsureConfigured();

        /// <summary>A new document with the values of the entity.</summary>
        public static TDocument ToDocument(T entity) => entity == null ? null! : Mapper<TDocument>.Map(entity);

        /// <summary>The existing document with the values of the entity set on it, or a new document when there is none.</summary>
        public static TDocument ToDocument(T entity, TDocument? existingDocument)
        {
            if (entity == null)
                return existingDocument!;

            return existingDocument == null ? Mapper<TDocument>.Map(entity) : Mapper<TDocument>.Map(entity, existingDocument);
        }

        /// <summary>A new entity with the values of the document.</summary>
        public static T ToEntity(TDocument document) => document == null ? null! : Mapper<T>.Map(document);

        /// <summary>A new entity for each document.</summary>
        public static IEnumerable<T> ToEntities(IEnumerable<TDocument> documents) => documents == null ? new List<T>() : Mapper<T>.MapAll(documents);
    }
}
