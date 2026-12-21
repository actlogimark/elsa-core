using System;
using System.IO;
using Elsa.Activities.File.Models;
using IsomerAce;

namespace Elsa.Activities.File.Services
{
    /// <summary>
    /// Maps what a file system watcher reports to the event a workflow gets as input.
    /// The change type and the full path are matched by name by IsomerAce; the rest is set here.
    /// </summary>
    public static class FileSystemEventMapping
    {
        static FileSystemEventMapping()
        {
            Mapper<FileSystemEventArgs, FileSystemEvent>.Configure(map => map
                .Set(model => model.Directory, args => Path.GetDirectoryName(args.FullPath)!)
                .Set(model => model.FileName, args => args.Name!)
                .Set(model => model.TimeStamp, _ => DateTime.Now));

            Mapper<RenamedEventArgs, FileSystemEvent>.Configure(map => map
                .Set(model => model.Directory, args => Path.GetDirectoryName(args.FullPath)!)
                .Set(model => model.FileName, args => args.Name!)
                .Set(model => model.TimeStamp, _ => DateTime.Now)
                .Set(model => model.OldFileName, args => args.OldName!)
                .Set(model => model.OldFullPath, args => Path.GetDirectoryName(args.OldFullPath)!));
        }

        /// <summary>The event for a change; a rename carries the old name too.</summary>
        public static FileSystemEvent ToEvent(FileSystemEventArgs args) =>
            args is RenamedEventArgs renamed ? Mapper<FileSystemEvent>.Map(renamed) : Mapper<FileSystemEvent>.Map(args);
    }
}
