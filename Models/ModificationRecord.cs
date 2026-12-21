namespace SicXeAssembler.Models;

/// <summary>M record. Owner: Bebo.</summary>
public sealed class ModificationRecord : ObjectRecord
{
    /// <summary>Address of the field, relative to the start of the control section.</summary>
    public int Address { get; init; }
    /// <summary>05 for a format 4 address field, 06 for a WORD.</summary>
    public int LengthInHalfBytes { get; init; }
    public char Sign { get; init; } = '+';
    public string Symbol { get; init; } = "";

    public override string ToRecordString() =>
        throw new NotImplementedException("Bebo: ModificationRecord.ToRecordString");
}
