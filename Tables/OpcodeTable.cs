using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Tables;

/// <summary>Instruction set loaded from JSON. Owner: Engy.</summary>
public class OpcodeTable : IOpcodeTable
{
    private readonly Dictionary<string, InstructionDefinition> _instructions =
        new(StringComparer.OrdinalIgnoreCase);

    public void Load(string filePath)
    {
        // TODO: clear the dictionary
        // TODO: ReadJson(filePath)
        // TODO: convert every DTO with ToDefinition and add it to the dictionary
        throw new NotImplementedException("Engy: OpcodeTable.Load");
    }

    public bool TryGet(string mnemonic, out InstructionDefinition? definition) =>
        _instructions.TryGetValue(mnemonic, out definition);

    public IReadOnlyCollection<InstructionDefinition> GetAll() =>
        _instructions.Values.ToList();

    private static IReadOnlyList<InstructionDto> ReadJson(string filePath) =>
        throw new NotImplementedException("Engy: OpcodeTable.ReadJson");

    private static InstructionDefinition ToDefinition(InstructionDto dto) =>
        throw new NotImplementedException("Engy: OpcodeTable.ToDefinition");

    private static byte ParseOpcode(string hex) =>
        throw new NotImplementedException("Engy: OpcodeTable.ParseOpcode");

    /// <summary>Shape of the JSON, where the opcode is a hex string.</summary>
    private sealed record InstructionDto(string Mnemonic, string Opcode, List<int> Formats);
}
