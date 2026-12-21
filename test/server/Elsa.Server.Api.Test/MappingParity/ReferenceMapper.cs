using AutoMapper;
using Elsa.Activities.File.MapperProfiles;
using Elsa.Mapping;
using Elsa.Server.Api.Mapping;

namespace Elsa.Server.Api.Test.MappingParity
{
    /// <summary>AutoMapper with the profiles Elsa registered, as the reference the new mappings are compared with.</summary>
    internal static class ReferenceMapper
    {
        public static readonly IMapper Instance = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<NodaTimeProfile>();
            configuration.AddProfile<CloningProfile>();
            configuration.AddProfile<ExceptionProfile>();
            configuration.AddProfile<Elsa.Server.Api.Mapping.AutoMapperProfile>();
            configuration.AddProfile<FileSystemEventProfile>();
            configuration.AddProfile<Elsa.Persistence.YesSql.Mapping.AutoMapperProfile>();
            configuration.AddProfile<Elsa.Webhooks.Persistence.YesSql.Mapping.AutoMapperProfile>();
            configuration.AddProfile<Elsa.WorkflowSettings.Persistence.YesSql.Mapping.AutoMapperProfile>();
            configuration.AddProfile<Elsa.Indexing.Profiles.ElasticsearchProfile>();
        }).CreateMapper();
    }
}
