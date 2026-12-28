namespace SicXeAssembler.Models;

/// <summary>Base class of H, D, R, T, M and E records. Owner: Bebo.</summary>
public abstract class ObjectRecord
{
    public abstract string ToRecordString();

    /// <summary>Names in H, D and R records are exactly 6 characters wide.</summary>
    protected static string Pad(string name) => (name.Length > 6 ? name[..6] : name).PadRight(6);
}

public sealed class HeaderRecord : ObjectRecord
{
    public string ProgramName { get; init; } = "";
    public int StartAddress { get; init; }
    public int Length { get; init; }

    public override string ToRecordString() =>
        $"H^{Pad(ProgramName)}^{StartAddress & 0xFFFFFF:X6}^{Length & 0xFFFFFF:X6}";
}

public sealed class DefineRecord : ObjectRecord
{
    public IReadOnlyList<(string Name, int Address)> Definitions { get; init; } = [];

    public override string ToRecordString() =>
        "D^" + string.Join("^", Definitions.Select(d => $"{Pad(d.Name)}^{d.Address & 0xFFFFFF:X6}"));
}

public sealed class ReferRecord : ObjectRecord
{
    public IReadOnlyList<string> Names { get; init; } = [];

    public override string ToRecordString() =>
        "R^" + string.Join("^", Names.Select(Pad));
}

public sealed class TextRecord : ObjectRecord
{
    public int StartAddress { get; init; }
    /// <summary>One entry per object code, in address order. At most 30 bytes in total.</summary>
    public IReadOnlyList<byte[]> ObjectCodes { get; init; } = [];

    public override string ToRecordString()
    {
        int length = ObjectCodes.Sum(code => code.Length);
        string codes = string.Join("^", ObjectCodes.Select(code => Convert.ToHexString(code)));
        return $"T^{StartAddress:X6}^{length:X2}^{codes}";
    }
}

public sealed class EndRecord : ObjectRecord
{
    public int? FirstExecutableAddress { get; init; }

    public override string ToRecordString() =>
        FirstExecutableAddress is { } address ? $"E^{address & 0xFFFFFF:X6}" : "E";
}

/// <summary>All records of one control section, in output order.</summary>
public sealed class ObjectProgram
{
    public string SectionName { get; init; } = "";
    public IReadOnlyList<ObjectRecord> Records { get; init; } = [];
}
