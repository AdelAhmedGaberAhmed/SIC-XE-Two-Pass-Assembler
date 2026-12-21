using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface IConstantParser
{
    bool IsConstant(string text);

    /// <summary>C'EOF' gives 45 4F 46, X'F1' gives F1.</summary>
    byte[] ToBytes(string text);
}
