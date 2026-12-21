using Elsa.Models;
using Elsa.Server.Api.Endpoints.WorkflowDefinitions;
using Elsa.Server.Api.Endpoints.WorkflowInstances;
using Elsa.Server.Api.Endpoints.WorkflowRegistry;
using Elsa.Server.Api.Mapping;
using Elsa.Services.Models;
using Xunit;

namespace Elsa.Server.Api.Test.MappingParity
{
    /// <summary>The API's models are what AutoMapper made of the same blueprints, definitions and instances.</summary>
    public class ModelParityTests
    {
        [Fact]
        public void WorkflowBlueprintModel_WithActivityProperties_IsWhatAutoMapperMade()
        {
            var source = TestData.WorkflowBlueprint();
            var input = new Dictionary<string, Variables> { ["activity-1"] = new Variables().Set("Text", "Hello"), ["activity-2"] = new Variables() };
            var output = new Dictionary<string, Variables> { ["activity-1"] = new Variables().Set("Output", null), ["activity-2"] = new Variables() };

            var expected = ReferenceMapper.Instance.Map<WorkflowBlueprintModel>(source, options =>
            {
                options.Items[ActivityBlueprintConverter.ActivityInputPropertiesKey] = input;
                options.Items[ActivityBlueprintConverter.ActivityOutputPropertiesKey] = output;
            });
            var actual = ModelMapping.ToModel(source, new ActivityProperties(input, output));

            Assert.Equal(GraphShape.Describe(expected, Sources(source, input, output)), GraphShape.Describe(actual, Sources(source, input, output)));
        }

        [Fact]
        public void WorkflowBlueprintModel_WithoutActivityProperties_IsWhatAutoMapperMade()
        {
            var source = TestData.WorkflowBlueprint();

            // AutoMapper has items to look in only when the call is made with options.
            var expected = ReferenceMapper.Instance.Map<WorkflowBlueprintModel>(source, _ => { });
            var actual = ModelMapping.ToModel(source, ActivityProperties.None);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void EmptyWorkflowBlueprintModel_IsWhatAutoMapperMade()
        {
            var source = new WorkflowBlueprint { Activities = null!, Connections = null!, Variables = null! };

            var expected = ReferenceMapper.Instance.Map<WorkflowBlueprintModel>(source, _ => { });
            var actual = ModelMapping.ToModel(source, ActivityProperties.None);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void WorkflowBlueprintSummaries_AreWhatAutoMapperMade()
        {
            IEnumerable<IWorkflowBlueprint> source = new List<IWorkflowBlueprint> { TestData.WorkflowBlueprint(), new WorkflowBlueprint() };

            var expected = ReferenceMapper.Instance.Map<IEnumerable<WorkflowBlueprintSummaryModel>>(source).ToList();
            var actual = ModelMapping.ToSummaries(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void WorkflowInstanceSummaries_AreWhatAutoMapperMade()
        {
            IEnumerable<WorkflowInstance> source = new List<WorkflowInstance> { TestData.WorkflowInstance(), new WorkflowInstance() };

            var expected = ReferenceMapper.Instance.Map<ICollection<WorkflowInstanceSummaryModel>>(source);
            var actual = ModelMapping.ToSummaries(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void WorkflowDefinitionSummaries_AreWhatAutoMapperMade()
        {
            IEnumerable<WorkflowDefinition> source = new List<WorkflowDefinition> { TestData.WorkflowDefinition(), new WorkflowDefinition() };

            var expected = ReferenceMapper.Instance.Map<IList<WorkflowDefinitionSummaryModel>>(source);
            var actual = ModelMapping.ToSummaries(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void WorkflowDefinitionVersions_AreWhatAutoMapperMade()
        {
            IEnumerable<WorkflowDefinition> source = new List<WorkflowDefinition> { TestData.WorkflowDefinition(), new WorkflowDefinition() };

            var expected = ReferenceMapper.Instance.Map<IList<WorkflowDefinitionVersionModel>>(source);
            var actual = ModelMapping.ToVersions(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void SummariesAndVersions_OfDefinitionsWithNothingInThem_AreWhatAutoMapperMade()
        {
            IEnumerable<WorkflowDefinition> source = new List<WorkflowDefinition>
            {
                new() { Variables = null!, CustomAttributes = null!, Activities = null!, Connections = null! }
            };

            Assert.Equal(
                GraphShape.Describe(ReferenceMapper.Instance.Map<IList<WorkflowDefinitionSummaryModel>>(source), source),
                GraphShape.Describe(ModelMapping.ToSummaries(source), source));

            Assert.Equal(
                GraphShape.Describe(ReferenceMapper.Instance.Map<IList<WorkflowDefinitionVersionModel>>(source), source),
                GraphShape.Describe(ModelMapping.ToVersions(source), source));
        }

        [Fact]
        public void WorkflowInstanceSummaries_WithCollectionsInTheMetadata_AreWhatAutoMapperMade()
        {
            var instance = TestData.WorkflowInstance();
            instance.Metadata = new Dictionary<string, object?>
            {
                ["Lines"] = new List<string> { "a", "b" },
                ["Nested"] = new Dictionary<string, object?> { ["Key"] = "Value" },
                ["Json"] = Newtonsoft.Json.Linq.JObject.Parse("{\"a\":[1,2]}")
            };
            IEnumerable<WorkflowInstance> source = new List<WorkflowInstance> { instance };

            var expected = ReferenceMapper.Instance.Map<ICollection<WorkflowInstanceSummaryModel>>(source);
            var actual = ModelMapping.ToSummaries(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void WorkflowInstanceSummaries_WithAnotherComparerInTheMetadata_AreWhatAutoMapperMade()
        {
            var instance = TestData.WorkflowInstance();
            instance.Metadata = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase) { ["Name"] = "value" };
            IEnumerable<WorkflowInstance> source = new List<WorkflowInstance> { instance };

            var expected = ReferenceMapper.Instance.Map<ICollection<WorkflowInstanceSummaryModel>>(source);
            var actual = ModelMapping.ToSummaries(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
            Assert.Equal(expected.First().Metadata.ContainsKey("name"), actual.First().Metadata.ContainsKey("name"));
        }

        [Fact]
        public void NoSequenceAtAll_GivesWhatAutoMapperGave()
        {
            IEnumerable<WorkflowDefinition>? definitions = null;
            IEnumerable<WorkflowInstance>? instances = null;
            IEnumerable<IWorkflowBlueprint>? blueprints = null;

            Assert.Equal(GraphShape.Describe(ReferenceMapper.Instance.Map<IList<WorkflowDefinitionVersionModel>>(definitions), null), GraphShape.Describe(ModelMapping.ToVersions(definitions!), null));
            Assert.Equal(GraphShape.Describe(ReferenceMapper.Instance.Map<IList<WorkflowDefinitionSummaryModel>>(definitions), null), GraphShape.Describe(ModelMapping.ToSummaries(definitions!), null));
            Assert.Equal(GraphShape.Describe(ReferenceMapper.Instance.Map<ICollection<WorkflowInstanceSummaryModel>>(instances), null), GraphShape.Describe(ModelMapping.ToSummaries(instances!), null));
            Assert.Equal(GraphShape.Describe(ReferenceMapper.Instance.Map<IEnumerable<WorkflowBlueprintSummaryModel>>(blueprints), null), GraphShape.Describe(ModelMapping.ToSummaries(blueprints!), null));
        }

        [Fact]
        public void WorkflowBlueprintModel_OfActivitiesWithoutAParent_IsWhatAutoMapperMade()
        {
            var source = new WorkflowBlueprint { Id = "definition-1", Type = "Workflow" };
            source.Activities.Add(new ActivityBlueprint { Id = "activity-1", Type = "WriteLine" });

            var expected = ReferenceMapper.Instance.Map<WorkflowBlueprintModel>(source, _ => { });
            var actual = ModelMapping.ToModel(source, ActivityProperties.None);

            Assert.Null(actual.ParentId);
            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void AnActivityThePropertiesDoNotHold_IsAKeyNotFoundException_WhereAutoMapperWrappedOne()
        {
            var source = TestData.WorkflowBlueprint();
            var none = new Dictionary<string, Variables>();

            var old = Assert.Throws<AutoMapper.AutoMapperMappingException>(() => ReferenceMapper.Instance.Map<WorkflowBlueprintModel>(source, options =>
            {
                options.Items[ActivityBlueprintConverter.ActivityInputPropertiesKey] = none;
                options.Items[ActivityBlueprintConverter.ActivityOutputPropertiesKey] = none;
            }));
            Assert.IsType<KeyNotFoundException>(old.InnerException);

            Assert.Throws<KeyNotFoundException>(() => ModelMapping.ToModel(source, new ActivityProperties(none, none)));
        }

        [Fact]
        public async Task ModelsMadeAtTheSameTime_EachGetTheirOwnActivityProperties()
        {
            var source = TestData.WorkflowBlueprint();

            var models = await Task.WhenAll(Enumerable.Range(0, 200).Select(number => Task.Run(() =>
            {
                var input = new Dictionary<string, Variables> { ["activity-1"] = new Variables().Set("Number", number), ["activity-2"] = new Variables() };
                var output = new Dictionary<string, Variables> { ["activity-1"] = new Variables(), ["activity-2"] = new Variables() };
                return (number, model: ModelMapping.ToModel(source, new ActivityProperties(input, output)));
            })));

            Assert.All(models, x => Assert.Equal(x.number, x.model.Activities.First().InputProperties.Get("Number")));
        }

        [Fact]
        public void NoSummaries_FromNoSources()
        {
            Assert.Empty(ModelMapping.ToSummaries(Array.Empty<IWorkflowBlueprint>()));
            Assert.Empty(ModelMapping.ToSummaries(Array.Empty<WorkflowInstance>()));
            Assert.Empty(ModelMapping.ToSummaries(Array.Empty<WorkflowDefinition>()));
            Assert.Empty(ModelMapping.ToVersions(Array.Empty<WorkflowDefinition>()));
        }

        private static object[] Sources(params object[] sources) => sources;
    }
}
