using SicXeAssembler.Interfaces;

namespace SicXeAssembler.Core;

/// <summary>C'..' and X'..' constants, used by BYTE and by literals. Owner: Engy.</summary>
public class ConstantParser : IConstantParser
{
   public bool IsConstant(string text)
{
    if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
        return false;

    return (text[0] == 'C' || text[0] == 'c' ||
            text[0] == 'X' || text[0] == 'x') &&
           text[1] == '\'' &&
           text[^1] == '\'';
}
    public byte[] ToBytes(string text)
{
    if (!IsConstant(text))
        throw new FormatException("Invalid constant format.");

    string value = text[2..^1];

    if (char.ToUpperInvariant(text[0]) == 'C')
        return FromCharacters(value);

    return FromHex(value);
}

  private static byte[] FromCharacters(string characters)
{
    return System.Text.Encoding.ASCII.GetBytes(characters);
}

    private static byte[] FromHex(string digits)
{
    if (string.IsNullOrEmpty(digits) || digits.Length % 2 != 0)
        throw new FormatException("Hexadecimal constant must have an even number of digits.");

    try
    {
        return Convert.FromHexString(digits);
    }
    catch (FormatException)
    {
        throw new FormatException("Invalid hexadecimal constant.");
    }
}
}
