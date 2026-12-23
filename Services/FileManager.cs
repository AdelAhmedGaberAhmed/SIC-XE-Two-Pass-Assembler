
using SicXeAssembler.Interfaces;
using System.Text;

namespace SicXeAssembler.Services;

/// <summary>Owner: Aya.</summary>
public class FileManager : IFileManager
{
    public IReadOnlyList<string> ReadSource(string path)
    {
        var lines = File.ReadAllLines(path, Encoding.UTF8);

        foreach (var line in lines)
        {
            if (line.Contains('\uFFFD'))
            {
                return File.ReadAllLines(path, Encoding.Latin1);
            }
        }

        return lines;
    }

    public void WriteLines(string path, IEnumerable<string> lines)
    {
        EnsureDirectory(path);
        File.WriteAllLines(path, lines, Encoding.UTF8);
    }

    public void DeleteIfExists(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    private static void EnsureDirectory(string filePath)
    {
        string? directory = Path.GetDirectoryName(filePath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}
