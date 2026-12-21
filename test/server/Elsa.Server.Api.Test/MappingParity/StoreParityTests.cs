using System.Runtime.CompilerServices;
using Elsa.Indexing.Models;
using Elsa.Models;
using Elsa.Persistence.EntityFramework.Core.Stores;
using Elsa.Persistence.YesSql.Documents;
using Elsa.Persistence.YesSql.Mapping;
using Elsa.Webhooks.Models;
using Elsa.Webhooks.Persistence.YesSql.Documents;
using Elsa.Webhooks.Persistence.YesSql.Stores;
using Elsa.WorkflowSettings.Models;
using Elsa.WorkflowSettings.Persistence.YesSql.Documents;
using Elsa.WorkflowSettings.Persistence.YesSql.Stores;
using IsomerAce;
using Newtonsoft.Json.Linq;
using NodaTime;
using Xunit;

namespace Elsa.Server.Api.Test.MappingParity
{
    /// <summary>
    /// The mappings of the YesSql stores, the Entity Framework stores and the Elasticsearch index give what AutoMapper gave with the old profiles.
    /// </summary>
    public class StoreParityTests
    {
        static StoreParityTests()
        {
            // The stores of these two packages configure the pair of their own entity and document.
            RuntimeHelpers.RunClassConstructor(typeof(YesSqlWebhookDefinitionStore).TypeHandle);
            RuntimeHelpers.RunClassConstructor(typeof(YesSqlWorkflowSettingsStore).TypeHandle);
            RuntimeHelpers.RunClassConstructor(typeof(Elsa.Indexing.Services.IndexMapping).TypeHandle);
        }

        [Fact]
        public void WorkflowInstance_ToItsDocumentAndBack() =>
            AssertDocumentParity<WorkflowInstance, WorkflowInstanceDocument>(TestData.WorkflowInstance(), () => new WorkflowInstanceDocument { Id = 7, InstanceId = "old", Name = "old", Variables = new Variables().Set("Old", 1) });

        [Fact]
        public void WorkflowInstanceWithNothingInIt_ToItsDocumentAndBack() =>
            AssertDocumentParity<WorkflowInstance, WorkflowInstanceDocument>(
                new WorkflowInstance { Id = "instance-2", Variables = null!, ActivityData = null!, ScheduledActivities = null!, Scopes = null!, Metadata = null! },
                () => new WorkflowInstanceDocument { Id = 7 });

        [Fact]
        public void WorkflowInstanceWithOtherComparers_ToItsDocumentAndBack()
        {
            var instance = TestData.WorkflowInstance();
            instance.ActivityData = new Dictionary<string, IDictionary<string, object?>>(StringComparer.OrdinalIgnoreCase)
            {
                ["activity-1"] = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase) { ["Text"] = "before" },
                ["activity-2"] = null!
            };

            AssertDocumentParity<WorkflowInstance, WorkflowInstanceDocument>(instance, () => new WorkflowInstanceDocument { Id = 7 });
        }

        [Fact]
        public void WorkflowDefinition_ToItsDocumentAndBack() =>
            AssertDocumentParity<WorkflowDefinition, WorkflowDefinitionDocument>(TestData.WorkflowDefinition(), () => new WorkflowDefinitionDocument { Id = 7, DefinitionVersionId = "old", Name = "old" });

        [Fact]
        public void WorkflowDefinitionWithNothingInIt_ToItsDocumentAndBack() =>
            AssertDocumentParity<WorkflowDefinition, WorkflowDefinitionDocument>(
                new WorkflowDefinition { Id = "version-2", Variables = null!, CustomAttributes = null!, Activities = null!, Connections = null! },
                () => new WorkflowDefinitionDocument { Id = 7 });

        [Fact]
        public void WorkflowExecutionLogRecord_ToItsDocumentAndBack() =>
            AssertDocumentParity<WorkflowExecutionLogRecord, WorkflowExecutionLogRecordDocument>(
                new WorkflowExecutionLogRecord("record-1", "tenant-1", "instance-1", "activity-1", "WriteLine", Instant.FromUtc(2026, 12, 20, 8, 30), "Executed", "A message", "A source", JObject.Parse("{\"a\":[1,2]}")),
                () => new WorkflowExecutionLogRecordDocument { Id = 7, RecordId = "old", Message = "old" });

        [Fact]
        public void WorkflowExecutionLogRecordWithNothingInIt_ToItsDocumentAndBack() =>
            AssertDocumentParity<WorkflowExecutionLogRecord, WorkflowExecutionLogRecordDocument>(new WorkflowExecutionLogRecord { Id = "record-2" }, () => new WorkflowExecutionLogRecordDocument { Id = 7, TenantId = "old" });

        [Fact]
        public void Bookmark_ToItsDocumentAndBack() =>
            AssertDocumentParity<Bookmark, BookmarkDocument>(Bookmark(), () => new BookmarkDocument { Id = 7, BookmarkId = "old", Hash = "old", CorrelationId = "old" });

        [Fact]
        public void Trigger_ToItsDocumentAndBack() =>
            AssertDocumentParity<Trigger, TriggerDocument>(
                new Trigger { Id = "trigger-1", TenantId = "tenant-1", Hash = "hash", Model = "{}", ModelType = "Model", ActivityType = "HttpEndpoint", ActivityId = "activity-1", WorkflowDefinitionId = "definition-1" },
                () => new TriggerDocument { Id = 7, TriggerId = "old", Hash = "old" });

        [Fact]
        public void WebhookDefinition_ToItsDocumentAndBack() =>
            AssertDocumentParity<WebhookDefinition, WebhookDefinitionDocument>(
                new WebhookDefinition { Id = "webhook-1", TenantId = "tenant-1", Name = "Name", Path = "/path", Description = "Description", PayloadTypeName = "Payload", IsEnabled = true },
                () => new WebhookDefinitionDocument { Id = 7, DefinitionId = "old", Name = "old", Description = "old" });

        [Fact]
        public void WorkflowSetting_ToItsDocumentAndBack() =>
            AssertDocumentParity<WorkflowSetting, WorkflowSettingDocument>(
                new WorkflowSetting { Id = "setting-1", WorkflowBlueprintId = "definition-1", Key = "Key", Value = null },
                () => new WorkflowSettingDocument { Id = 7, SettingId = "old", Value = "old" });

        [Fact]
        public void NothingToMap_GivesWhatAutoMapperGave()
        {
            Bookmark? bookmark = null;
            BookmarkDocument? document = null;
            IEnumerable<BookmarkDocument>? documents = null;
            var existing = new BookmarkDocument { Id = 7, BookmarkId = "old" };

            Assert.Equal(ReferenceMapper.Instance.Map<BookmarkDocument>(bookmark), EntityMapping<Bookmark, BookmarkDocument>.ToDocument(bookmark!));
            Assert.Equal(ReferenceMapper.Instance.Map<Bookmark>(document), EntityMapping<Bookmark, BookmarkDocument>.ToEntity(document!));
            Assert.Equal(GraphShape.Describe(ReferenceMapper.Instance.Map<IEnumerable<Bookmark>>(documents), null), GraphShape.Describe(EntityMapping<Bookmark, BookmarkDocument>.ToEntities(documents!), null));
            Assert.Equal(ReferenceEquals(ReferenceMapper.Instance.Map(bookmark, existing), existing), ReferenceEquals(EntityMapping<Bookmark, BookmarkDocument>.ToDocument(bookmark!, existing), existing));
            Assert.Equal("old", existing.BookmarkId);
        }

        [Fact]
        public void AnEntityFrameworkSaveOfAnyOtherEntity_PassesTheEntityOn_AsAutoMapperDid()
        {
            var bookmark = Bookmark();
            var existing = new Bookmark { Id = "old", Hash = "old" };

            var expected = ReferenceMapper.Instance.Map(bookmark, existing);
            var actual = EntityCopy.Onto(bookmark, existing);

            Assert.Same(bookmark, expected);
            Assert.Same(bookmark, actual);
            Assert.Equal("old", existing.Hash);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void AnEntityFrameworkSaveOfAWorkflowDefinition_SetsItsValuesOnTheExistingOne(bool empty)
        {
            WorkflowDefinition Source() => empty
                ? new WorkflowDefinition { Id = "version-2", Variables = null!, CustomAttributes = null!, Activities = null!, Connections = null! }
                : TestData.WorkflowDefinition();
            WorkflowDefinition Existing() => new() { Id = "old", Name = "old", Activities = new List<ActivityDefinition> { new() { ActivityId = "old" } } };

            var source = Source();
            var expectedExisting = Existing();
            var actualExisting = Existing();

            var expected = ReferenceMapper.Instance.Map(source, expectedExisting);
            var actual = EntityCopy.Onto(source, actualExisting);

            Assert.Same(expectedExisting, expected);
            Assert.Same(actualExisting, actual);
            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void AnEntityFrameworkSaveOfAWorkflowInstance_SetsItsValuesOnTheExistingOne(bool empty)
        {
            WorkflowInstance Source() => empty
                ? new WorkflowInstance { Id = "instance-2", Variables = null!, ActivityData = null!, ScheduledActivities = null!, Scopes = null!, Faults = null!, Metadata = null! }
                : TestData.WorkflowInstance();
            WorkflowInstance Existing()
            {
                var existing = new WorkflowInstance { Id = "old", Name = "old" };
                existing.ActivityData["old"] = new Dictionary<string, object?> { ["Old"] = 1 };
                existing.Metadata["Old"] = 1;
                existing.BlockingActivities.Add(new BlockingActivity("old", "Old"));
                return existing;
            }

            var source = Source();
            var expectedExisting = Existing();
            var actualExisting = Existing();

            var expected = ReferenceMapper.Instance.Map(source, expectedExisting);
            var actual = EntityCopy.Onto(source, actualExisting);

            Assert.Same(expectedExisting, expected);
            Assert.Same(actualExisting, actual);
            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        private class OwnDefinition : WorkflowDefinition
        {
            public string? Own { get; set; }
        }

        [Fact]
        public void AnEntityFrameworkSaveOfAClassDerivedFromAWorkflowDefinition_IsWhatAutoMapperMade()
        {
            OwnDefinition Source() => new() { Id = "version-1", Name = "new", Own = "new", Activities = new List<ActivityDefinition> { new() { ActivityId = "activity-1" } } };
            OwnDefinition Existing() => new() { Id = "old", Name = "old", Own = "old" };

            var source = Source();
            var expectedExisting = Existing();
            var actualExisting = Existing();

            var expected = ReferenceMapper.Instance.Map(source, expectedExisting);
            var actual = EntityCopy.Onto(source, actualExisting);

            Assert.Equal(ReferenceEquals(expected, expectedExisting), ReferenceEquals(actual, actualExisting));
            Assert.Equal(ReferenceEquals(expected, source), ReferenceEquals(actual, source));
            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
            Assert.Equal(GraphShape.Describe(expectedExisting, source), GraphShape.Describe(actualExisting, source));
        }

        [Fact]
        public void WorkflowInstanceWithTheObsoleteFault_ToItsDocumentAndBack()
        {
            var instance = TestData.WorkflowInstance();
            instance.Faults = new SimpleStack<WorkflowFault>();
#pragma warning disable CS0618
            instance.Fault = new WorkflowFault(null, "A fault", "activity-1", null, false);
#pragma warning restore CS0618

            AssertDocumentParity<WorkflowInstance, WorkflowInstanceDocument>(instance, () => new WorkflowInstanceDocument { Id = 7, Fault = new WorkflowFault(null, "Old fault", "activity-2", null, false) });
        }

        [Fact]
        public void AnEntityFrameworkSaveOfAWorkflowInstanceWithTheObsoleteFault_OntoOneThatHasFaults_IsWhatAutoMapperMade()
        {
            WorkflowInstance Source()
            {
                var source = TestData.WorkflowInstance();
                source.Faults = new SimpleStack<WorkflowFault>();
#pragma warning disable CS0618
                source.Fault = new WorkflowFault(null, "A fault", "activity-1", null, false);
#pragma warning restore CS0618
                return source;
            }

            WorkflowInstance Existing()
            {
                var existing = new WorkflowInstance { Id = "old" };
                existing.Faults.Push(new WorkflowFault(null, "Old fault", "activity-2", null, false));
                return existing;
            }

            var expectedSource = Source();
            var actualSource = Source();
            var expected = ReferenceMapper.Instance.Map(expectedSource, Existing());
            var actual = EntityCopy.Onto(actualSource, Existing());

            Assert.Equal(GraphShape.Describe(expected, expectedSource), GraphShape.Describe(actual, actualSource));
            Assert.Equal(GraphShape.Describe(expectedSource, null), GraphShape.Describe(actualSource, null));
        }

        [Fact]
        public void WorkflowInstance_ToTheIndexAndBack()
        {
            var source = TestData.WorkflowInstance();

            var expected = ReferenceMapper.Instance.Map<ElasticWorkflowInstance>(source);
            var actual = Mapper<ElasticWorkflowInstance>.Map(source);
            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));

            expected.LastSavedAt = new DateTime(2026, 12, 20, 9, 0, 0, DateTimeKind.Unspecified);
            expected.FinishedAt = new DateTime(2026, 12, 20, 9, 0, 0, DateTimeKind.Local);
            IReadOnlyCollection<ElasticWorkflowInstance> found = new List<ElasticWorkflowInstance> { expected, new() { Id = "empty" } };
            Assert.Equal(
                GraphShape.Describe(ReferenceMapper.Instance.Map<List<WorkflowInstanceIndexModel>>(found), found),
                GraphShape.Describe(Mapper<WorkflowInstanceIndexModel>.MapAll(found), found));
        }

        [Fact]
        public void WorkflowInstanceWithNoTimes_ToTheIndex()
        {
            var source = new WorkflowInstance { Id = "instance-2" };

            Assert.Equal(GraphShape.Describe(ReferenceMapper.Instance.Map<ElasticWorkflowInstance>(source), source), GraphShape.Describe(Mapper<ElasticWorkflowInstance>.Map(source), source));
        }

        [Fact]
        public void WorkflowDefinition_ToTheIndexOfInstances_AsTheOldProfileHadIt()
        {
            var source = TestData.WorkflowDefinition();

            Assert.Equal(GraphShape.Describe(ReferenceMapper.Instance.Map<ElasticWorkflowInstance>(source), source), GraphShape.Describe(Mapper<ElasticWorkflowInstance>.Map(source), source));
        }

        [Fact]
        public void WhatIsFoundOfWorkflowDefinitions_ToTheIndexModels()
        {
            IReadOnlyCollection<ElasticWorkflowDefinition> found = new List<ElasticWorkflowDefinition>
            {
                new()
                {
                    Id = "version-1", DefinitionVersionId = "version-1", TenantId = "tenant-1", Name = "Name", DisplayName = "Display name", Description = "Description",
                    Version = 3, IsSingleton = true, IsEnabled = true, IsPublished = true, IsLatest = true,
                    Activities = new List<ElasticActivityDefinition> { new() { ActivityId = "activity-1", Name = "Name", DisplayName = "Display name", Description = "Description" }, new() }
                },
                new() { Activities = null! }
            };

            Assert.Equal(
                GraphShape.Describe(ReferenceMapper.Instance.Map<List<WorkflowDefinitionIndexModel>>(found), found),
                GraphShape.Describe(Mapper<WorkflowDefinitionIndexModel>.MapAll(found), found));
        }

        [Fact]
        public void ActivityDefinition_ToTheIndex()
        {
            var source = TestData.WorkflowDefinition().Activities.First();

            Assert.Equal(GraphShape.Describe(ReferenceMapper.Instance.Map<ElasticActivityDefinition>(source), source), GraphShape.Describe(Mapper<ElasticActivityDefinition>.Map(source), source));
        }

        [Fact]
        public void WorkflowDefinition_ToTheIndexOfDefinitions_IsMapped_WhereAutoMapperHadNoMapForIt()
        {
            var source = TestData.WorkflowDefinition();

            Assert.Throws<AutoMapper.AutoMapperMappingException>(() => ReferenceMapper.Instance.Map<ElasticWorkflowDefinition>(source));

            var actual = Mapper<ElasticWorkflowDefinition>.Map(source);
            Assert.Equal(source.Id, actual.Id);
            Assert.Equal(source.Activities.Select(x => x.ActivityId), actual.Activities.Select(x => x.ActivityId));
        }

        private static Bookmark Bookmark() => new()
        {
            Id = "bookmark-1", TenantId = "tenant-1", Hash = "hash", Model = "{}", ModelType = "Model", ActivityType = "SignalReceived", ActivityId = "activity-1", WorkflowInstanceId = "instance-1", CorrelationId = "correlation-1"
        };

        private static void AssertDocumentParity<T, TDocument>(T entity, Func<TDocument> existingDocument) where T : class where TDocument : class
        {
            // To a new document.
            var expectedDocument = ReferenceMapper.Instance.Map<TDocument>(entity);
            var actualDocument = EntityMapping<T, TDocument>.ToDocument(entity);
            Assert.Equal(GraphShape.Describe(expectedDocument, entity), GraphShape.Describe(actualDocument, entity));

            // To no document, which gives a new one.
            Assert.Equal(GraphShape.Describe(ReferenceMapper.Instance.Map(entity, (TDocument?)null), entity), GraphShape.Describe(EntityMapping<T, TDocument>.ToDocument(entity, null), entity));

            // Onto a document that exists.
            var expectedExisting = existingDocument();
            var actualExisting = existingDocument();
            Assert.Same(expectedExisting, ReferenceMapper.Instance.Map(entity, expectedExisting));
            Assert.Same(actualExisting, EntityMapping<T, TDocument>.ToDocument(entity, actualExisting));
            Assert.Equal(GraphShape.Describe(expectedExisting, entity), GraphShape.Describe(actualExisting, entity));

            // And back, one and many.
            Assert.Equal(GraphShape.Describe(ReferenceMapper.Instance.Map<T>(expectedDocument), expectedDocument), GraphShape.Describe(EntityMapping<T, TDocument>.ToEntity(expectedDocument), expectedDocument));

            IEnumerable<TDocument> documents = new List<TDocument> { expectedDocument, expectedExisting };
            Assert.Equal(GraphShape.Describe(ReferenceMapper.Instance.Map<IEnumerable<T>>(documents), documents), GraphShape.Describe(EntityMapping<T, TDocument>.ToEntities(documents), documents));
        }
    }
}
