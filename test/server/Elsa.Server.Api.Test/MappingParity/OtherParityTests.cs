using Elsa.Activities.File.Models;
using Elsa.Activities.File.Services;
using Elsa.Models;
using Xunit;

namespace Elsa.Server.Api.Test.MappingParity
{
    /// <summary>The file system event and the exception written to the execution log are what AutoMapper made.</summary>
    public class OtherParityTests
    {
        [Fact]
        public void FileSystemEvent_OfAChange_IsWhatAutoMapperMade()
        {
            var source = new FileSystemEventArgs(WatcherChangeTypes.Created, Path.Combine("C:", "inbox", "orders"), "order.csv");

            var expected = ReferenceMapper.Instance.Map<FileSystemEvent>(source);
            var actual = FileSystemEventMapping.ToEvent(source);

            Assert.Equal(GraphShape.Describe(WithoutTimeStamp(expected), source), GraphShape.Describe(WithoutTimeStamp(actual), source));
        }

        [Fact]
        public void FileSystemEvent_OfARename_IsWhatAutoMapperMade()
        {
            // Declared as the base class, as the watcher's handler gets it.
            FileSystemEventArgs source = new RenamedEventArgs(WatcherChangeTypes.Renamed, Path.Combine("C:", "inbox", "orders"), "new.csv", "old.csv");

            var expected = ReferenceMapper.Instance.Map<FileSystemEvent>(source);
            var actual = FileSystemEventMapping.ToEvent(source);

            Assert.Equal("old.csv", actual.OldFileName);
            Assert.Equal(GraphShape.Describe(WithoutTimeStamp(expected), source), GraphShape.Describe(WithoutTimeStamp(actual), source));
        }

        [Fact]
        public void FileSystemEvent_WithoutADirectoryOrAName_IsWhatAutoMapperMade()
        {
            var source = new FileSystemEventArgs(WatcherChangeTypes.Deleted, "", null);

            var expected = ReferenceMapper.Instance.Map<FileSystemEvent>(source);
            var actual = FileSystemEventMapping.ToEvent(source);

            Assert.Equal(GraphShape.Describe(WithoutTimeStamp(expected), source), GraphShape.Describe(WithoutTimeStamp(actual), source));
        }

        [Fact]
        public void FileSystemEvent_HasTheLocalTimeOfTheCall()
        {
            var before = DateTime.Now;
            var actual = FileSystemEventMapping.ToEvent(new FileSystemEventArgs(WatcherChangeTypes.Changed, "C:", "order.csv"));
            var after = DateTime.Now;

            Assert.InRange(actual.TimeStamp, before, after);
            Assert.Equal(DateTimeKind.Local, actual.TimeStamp.Kind);
        }

        [Fact]
        public void SimpleException_IsWhatAutoMapperMade()
        {
            Exception source;
            try
            {
                throw new InvalidOperationException("Broken", new ArgumentException("Inner")) { Data = { ["Key"] = "Value" } };
            }
            catch (Exception e)
            {
                source = e;
            }

            var expected = ReferenceMapper.Instance.Map<SimpleException>(source);
            var actual = SimpleException.FromException(source);

            Assert.Equal(GraphShape.Describe(expected, source), GraphShape.Describe(actual, source));
        }

        // The time stamp is the clock at the moment of each call, so it is taken out of the comparison.
        private static FileSystemEvent WithoutTimeStamp(FileSystemEvent model)
        {
            model.TimeStamp = default;
            return model;
        }
    }
}
