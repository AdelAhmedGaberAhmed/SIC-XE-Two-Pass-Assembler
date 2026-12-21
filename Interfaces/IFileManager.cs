namespace SicXeAssembler.Interfaces;

public interface IFileManager
{
    IReadOnlyList<string> ReadSource(string path);

    void WriteLines(string path, IEnumerable<string> lines);

    void DeleteIfExists(string path);
}
