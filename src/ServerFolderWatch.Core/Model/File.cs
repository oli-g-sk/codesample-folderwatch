namespace ServerFolderWatch.Core.Model;

public class File(string name) : FileSystemEntryBase(name)
{
    public long LastKnownSize { get; set; }
    
    public DateTime LastSnapshotTime { get; set; } = DateTime.MinValue;
    
    public int Version { get; set; } = 0;
}