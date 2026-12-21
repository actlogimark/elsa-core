using Elsa.Models;
using Elsa.Services;
using Xunit;

namespace Elsa.Server.Api.Test.MappingParity
{
    /// <summary>
    /// The cloner gives what AutoMapper's map of a class to itself gave: the same values, and the same choice of
    /// which objects the clone shares with the original and which are its own.
    /// </summary>
    public class CloneParityTests
    {
        private readonly ICloner _cloner = new IsomerAceCloner();

        [Fact]
        public void WorkflowDefinition_IsClonedAsAutoMapperClonedIt()
        {
            var source = TestData.WorkflowDefinition();

            var expected = ReferenceMapper.Instance.Map<WorkflowDefinition>(source);
            var actual = _cloner.Clone(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void WorkflowInstance_IsClonedAsAutoMapperClonedIt()
        {
            var source = TestData.WorkflowInstance();

            var expected = ReferenceMapper.Instance.Map<WorkflowInstance>(source);
            var actual = _cloner.Clone(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void EmptyWorkflowDefinition_IsClonedAsAutoMapperClonedIt()
        {
            var source = new WorkflowDefinition { Activities = null!, Connections = null!, Variables = null!, CustomAttributes = null! };

            var expected = ReferenceMapper.Instance.Map<WorkflowDefinition>(source);
            var actual = _cloner.Clone(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void EmptyWorkflowInstance_IsClonedAsAutoMapperClonedIt()
        {
            var source = new WorkflowInstance
            {
                Variables = null!, ActivityData = null!, Metadata = null!, BlockingActivities = new HashSet<BlockingActivity>(),
                ScheduledActivities = null!, Scopes = null!, Faults = null!
            };

            var expected = ReferenceMapper.Instance.Map<WorkflowInstance>(source);
            var actual = _cloner.Clone(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void WorkflowInstanceWithTheObsoleteFault_IsClonedAsAutoMapperClonedIt()
        {
            // Setting Faults moves a Fault that is there into the stack, so the order the two are set in shows.
            var source = TestData.WorkflowInstance();
#pragma warning disable CS0618
            source.Fault = new WorkflowFault(null, "Old fault", "activity-2", null, false);
#pragma warning restore CS0618

            var expected = ReferenceMapper.Instance.Map<WorkflowInstance>(source);
            var actual = _cloner.Clone(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void NoWorkflowDefinition_IsClonedAsAutoMapperClonedIt()
        {
            WorkflowDefinition? source = null;

            var expected = ReferenceMapper.Instance.Map<WorkflowDefinition?>(source);
            var actual = _cloner.Clone(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void WorkflowDefinitionWithNestedCollections_IsClonedAsAutoMapperClonedIt()
        {
            var source = TestData.WorkflowDefinition();
            source.Variables.Set("Nested", new Dictionary<string, object?> { ["Lines"] = new List<string> { "a" }, ["Json"] = Newtonsoft.Json.Linq.JObject.Parse("{\"a\":[1,2]}") });

            var expected = ReferenceMapper.Instance.Map<WorkflowDefinition>(source);
            var actual = _cloner.Clone(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Fact]
        public void WorkflowInstanceWithOtherComparersAndAnEmptyActivity_IsClonedAsAutoMapperClonedIt()
        {
            var source = TestData.WorkflowInstance();
            source.Metadata = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase) { ["Name"] = "value" };
            source.ActivityData = new Dictionary<string, IDictionary<string, object?>>(StringComparer.OrdinalIgnoreCase)
            {
                ["activity-1"] = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase) { ["Text"] = "before" },
                ["activity-2"] = null!
            };

            var expected = ReferenceMapper.Instance.Map<WorkflowInstance>(source);
            var actual = _cloner.Clone(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
            Assert.Equal(expected.Metadata.ContainsKey("name"), actual.Metadata.ContainsKey("name"));
            Assert.Equal(expected.ActivityData.ContainsKey("ACTIVITY-1"), actual.ActivityData.ContainsKey("ACTIVITY-1"));
            Assert.Equal(ReferenceEquals(expected.ActivityData["activity-1"], source.ActivityData["activity-1"]), ReferenceEquals(actual.ActivityData["activity-1"], source.ActivityData["activity-1"]));
        }

        [Fact]
        public void TheDescription_TellsTwoSharedObjectsOfOneClassApart()
        {
            var source = TestData.WorkflowDefinition();
            var inOrder = new WorkflowDefinition { Activities = source.Activities.ToList() };
            var swapped = new WorkflowDefinition { Activities = source.Activities.Reverse().ToList() };

            Assert.NotEqual(GraphShape.Describe(inOrder, source), GraphShape.Describe(swapped, source));
        }

        [Fact]
        public void TheDescription_TellsASharedListFromACopiedOne()
        {
            var source = TestData.WorkflowDefinition();
            var shared = new WorkflowDefinition { Activities = source.Activities };
            var copied = new WorkflowDefinition { Activities = source.Activities.ToList() };

            Assert.NotEqual(GraphShape.Describe(shared, source), GraphShape.Describe(copied, source));
        }
    }
}
