using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Services;

/// <summary>Builds the H, D, R, T, M, E records. </summary>
public class ObjectProgramGenerator : IObjectProgramGenerator
{
    private const int MaxTextRecordBytes = 30;

    // D holds at most 6 (name, address) pairs and R at most 12 names per line (73 columns).
    private const int MaxDefinitionsPerRecord = 6;
    private const int MaxReferencesPerRecord = 12;

    public IReadOnlyList<ObjectProgram> Generate(AssemblyResult result)
    {
        // Nothing to write for a program with errors.
        if (result.Diagnostics.HasErrors)
        {
            return [];
        }

        return result.Sections
            .Select((section, index) => GenerateSection(section, result.InstructionSet, isFirst: index == 0))
            .ToList();
    }

    private ObjectProgram GenerateSection(ControlSection section, InstructionSetType instructionSet, bool isFirst)
    {
        // Order: H, D, R, T..., M..., E.
        var records = new List<ObjectRecord> { CreateHeader(section) };
        records.AddRange(CreateDefineRecords(section));
        records.AddRange(CreateReferRecords(section));
        records.AddRange(CreateTextRecords(section));
        records.AddRange(CreateModificationRecords(section));
        records.Add(CreateEndRecord(section, isFirst));

        return new ObjectProgram { SectionName = section.Name, Records = records };
    }

    private HeaderRecord CreateHeader(ControlSection section) => new()
    {
        ProgramName = section.Name,
        StartAddress = section.StartAddress,
        Length = section.Length
    };

    private IReadOnlyList<DefineRecord> CreateDefineRecords(ControlSection section)
    {
        var definitions = new List<(string Name, int Address)>();

        foreach (var name in section.ExternalDefinitions)
        {
            // A name without a symbol is reported by Pass 1, so there is nothing to write here.
            if (section.Symbols.TryGet(name, out var symbol) && symbol is not null)
            {
                definitions.Add((name, symbol.Value));
            }
        }

        return definitions
            .Chunk(MaxDefinitionsPerRecord)
            .Select(group => new DefineRecord { Definitions = group })
            .ToList();
    }

    private IReadOnlyList<ReferRecord> CreateReferRecords(ControlSection section) =>
        section.ExternalReferences
            .Chunk(MaxReferencesPerRecord)
            .Select(group => new ReferRecord { Names = group })
            .ToList();

    private IReadOnlyList<TextRecord> CreateTextRecords(ControlSection section)
    {
        // Only lines that produced bytes, in FINAL address order (OrderBy is stable).
        var lines = section.Lines
            .Where(l => l.ObjectCode is { Length: > 0 })
            .OrderBy(l => l.Address);

        var records = new List<TextRecord>();
        var current = new List<byte[]>();
        int start = 0;   // address of the first byte of the record being built
        int next = 0;    // address where the next byte must be for no gap
        int size = 0;    // bytes in the record being built

        void Flush()
        {
            if (current.Count > 0)
            {
                records.Add(new TextRecord { StartAddress = start, ObjectCodes = current.ToList() });
            }

            current.Clear();
            size = 0;
        }

        foreach (var line in lines)
        {
            int address = line.Address;

            // A long BYTE constant is cut into pieces of at most 30 bytes.
            foreach (var chunk in line.ObjectCode!.Chunk(MaxTextRecordBytes))
            {
                bool gap = address != next;
                bool full = size + chunk.Length > MaxTextRecordBytes;

                if (size > 0 && (gap || full))
                {
                    Flush();
                }

                if (size == 0)
                {
                    start = address;
                }

                current.Add(chunk);
                size += chunk.Length;
                address += chunk.Length;
                next = address;
            }
        }

        Flush();
        return records;
    }

    private IReadOnlyList<ModificationRecord> CreateModificationRecords(ControlSection section) =>
        // OrderBy is stable: two records at the same address (+ENDB then -LISTB) keep their order.
        section.Modifications.OrderBy(m => m.Address).ToList();

    private EndRecord CreateEndRecord(ControlSection section, bool isFirst)
    {
        if (!isFirst)
        {
            return new EndRecord();   // plain "E"
        }

        // First section: the END operand, or the program start when END has no operand.
        return new EndRecord { FirstExecutableAddress = section.FirstExecutableAddress ?? section.StartAddress };
    }
}
