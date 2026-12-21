namespace SicXeAssembler.Models;

/// <summary>Base class of H, D, R, T, M and E records. Owner: Bebo.</summary>
public abstract class ObjectRecord
{
    public abstract string ToRecordString();
}

public sealed class HeaderRecord : ObjectRecord
{
    public string ProgramName { get; init; } = "";
    public int StartAddress { get; init; }
    public int Length { get; init; }

    public override string ToRecordString() =>
        throw new NotImplementedException("Bebo: HeaderRecord.ToRecordString");
}

public sealed class DefineRecord : ObjectRecord
{
    public IReadOnlyList<(string Name, int Address)> Definitions { get; init; } = [];

    public override string ToRecordString() =>
        throw new NotImplementedException("Bebo: DefineRecord.ToRecordString");
}

public sealed class ReferRecord : ObjectRecord
{
    public IReadOnlyList<string> Names { get; init; } = [];

    public override string ToRecordString() =>
        throw new NotImplementedException("Bebo: ReferRecord.ToRecordString");
}

public sealed class TextRecord : ObjectRecord
{
    public int StartAddress { get; init; }
    /// <summary>One entry per object code, in address order. At most 30 bytes in total.</summary>
    public IReadOnlyList<byte[]> ObjectCodes { get; init; } = [];

    public override string ToRecordString() =>
        throw new NotImplementedException("Bebo: TextRecord.ToRecordString");
}

public sealed class EndRecord : ObjectRecord
{
    public int? FirstExecutableAddress { get; init; }

    public override string ToRecordString() =>
        throw new NotImplementedException("Bebo: EndRecord.ToRecordString");
}

/// <summary>All records of one control section, in output order.</summary>
public sealed class ObjectProgram
{
    public string SectionName { get; init; } = "";
    public IReadOnlyList<ObjectRecord> Records { get; init; } = [];
}
