using SicXeAssembler.Interfaces;

namespace SicXeAssembler.Services;

/// <summary>Owner: Aya.</summary>
public class FileManager : IFileManager
{
    public IReadOnlyList<string> ReadSource(string path) =>
        throw new NotImplementedException("Aya: FileManager.ReadSource");

    public void WriteLines(string path, IEnumerable<string> lines) =>
        throw new NotImplementedException("Aya: FileManager.WriteLines");

    public void DeleteIfExists(string path) =>
        throw new NotImplementedException("Aya: FileManager.DeleteIfExists");

    private static void EnsureDirectory(string filePath) =>
        throw new NotImplementedException("Aya: FileManager.EnsureDirectory");
}
