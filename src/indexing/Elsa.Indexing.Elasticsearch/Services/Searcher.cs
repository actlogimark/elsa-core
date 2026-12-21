using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Elsa.Indexing.Models;

using IsomerAce;

using Nest;

namespace Elsa.Indexing.Services
{

    public abstract class Searcher<TEntity> where TEntity : class, IElasticEntity
    {
        protected readonly ElasticsearchContext elasticsearchContext;

        static Searcher() => IndexMapping.EnsureConfigured();

        protected Searcher(ElasticsearchContext elasticsearchContext)
        {
            this.elasticsearchContext = elasticsearchContext;
        }

        protected IElasticClient Client => elasticsearchContext.Client;

        protected async Task<List<TModel>> SearchAsync<TModel>(string indexName,
            List<Func<QueryContainerDescriptor<TEntity>, QueryContainer>> filters,
            List<Func<QueryContainerDescriptor<TEntity>, QueryContainer>> shouldFilters,
            int from,
            int take,
            int minimumShouldMatches = 1,
            CancellationToken cancellationToken = default)
        {
            var result = await elasticsearchContext.Client.SearchAsync<TEntity>(r => r
                .Index(indexName)
                .TrackScores(true)
                .From(from)
                .Take(take)
                .Sort(s => s
                       .Field("_score", SortOrder.Descending)
                )
                .Query(q => q
                    .Bool(b => b
                        .Filter(filters)
                        .Should(shouldFilters)
                        .MinimumShouldMatch(1)
                    )
                )
             );

            return result.Documents == null ? new List<TModel>() : Mapper<TModel>.MapAll(result.Documents);
        }

        protected List<Func<QueryContainerDescriptor<TEntity>, QueryContainer>> GetEmptyQuery() => new List<Func<QueryContainerDescriptor<TEntity>, QueryContainer>>();
    }
}
