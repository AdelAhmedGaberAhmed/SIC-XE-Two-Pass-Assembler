namespace SicXeAssembler.Models;

public sealed class Literal
{
    /// <summary>As written in the source, e.g. =C'EOF' or =X'05'.</summary>
    public string Text { get; init; } = "";
    public byte[] Value { get; init; } = [];
    public int LineNumber { get; init; }

    /// <summary>Null until LTORG, CSECT or END places the literal.</summary>
    public int? Address { get; set; }
    public int BlockNumber { get; set; }
}
