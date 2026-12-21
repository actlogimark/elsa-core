using System.Threading;
using System.Threading.Tasks;

using Elsa.Indexing.Models;

using IsomerAce;

namespace Elsa.Indexing.Services
{
    public abstract class Indexer<TEntity, TElasticEntity>
        where TEntity : class
        where TElasticEntity : class, IElasticEntity
    {
        protected readonly ElasticsearchStore<TElasticEntity> elasticsearchStore;

        static Indexer() => IndexMapping.EnsureConfigured();

        public Indexer(ElasticsearchStore<TElasticEntity> elasticsearchStore)
        {
            this.elasticsearchStore = elasticsearchStore;
        }

        public Task DeleteAsync(string id, CancellationToken cancellationToken)
        {
            return elasticsearchStore.DeleteAsync(id, cancellationToken);
        }

        public Task IndexAsync(TEntity entity, CancellationToken cancellationToken)
        {
            var model = entity == null ? null! : Mapper<TElasticEntity>.Map(entity);
            return elasticsearchStore.SaveAsync(model, cancellationToken);
        }
    }
}
