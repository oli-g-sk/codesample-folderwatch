namespace ServerFolderWatch.Core.Model;

public class FolderSnapshot
{
    public IList<Folder> Subfolders { get; internal set; } = new List<Folder>();
    
    public IList<File> VersionedFiles { get; internal set; } = new List<File>();
    
    public IList<FileSystemEntryBase> GetAllEntries() => Subfolders.OfType<FileSystemEntryBase>()
        .Concat(VersionedFiles)
        .Order()
        .ToList();
}