using SicXeAssembler.Interfaces;

namespace SicXeAssembler.Core;

/// <summary>C'..' and X'..' constants, used by BYTE and by literals. Owner: Engy.</summary>
public class ConstantParser : IConstantParser
{
    public bool IsConstant(string text) =>
        throw new NotImplementedException("Engy: ConstantParser.IsConstant");

    public byte[] ToBytes(string text) =>
        throw new NotImplementedException("Engy: ConstantParser.ToBytes");

    private static byte[] FromCharacters(string characters) =>
        throw new NotImplementedException("Engy: ConstantParser.FromCharacters");

    private static byte[] FromHex(string digits) =>
        throw new NotImplementedException("Engy: ConstantParser.FromHex");
}
